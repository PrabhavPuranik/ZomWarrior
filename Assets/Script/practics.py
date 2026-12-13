import time
import pytest
from httpx import AsyncClient, ASGITransport
from sqlalchemy import insert
from sqlalchemy.ext.asyncio import create_async_engine, async_sessionmaker
from app.main import app
from app.database import Base, get_db
from app.models import Customer


@pytest.fixture
async def client():
    engine = create_async_engine("sqlite+aiosqlite:///:memory:")
    async with engine.begin() as conn:
        await conn.run_sync(Base.metadata.create_all)
    Session = async_sessionmaker(engine, expire_on_commit=False)

    async def override_db():
        async with Session() as s:
            yield s
            await s.commit()

    app.dependency_overrides[get_db] = override_db
    async with AsyncClient(transport=ASGITransport(app=app), base_url="http://test") as ac:
        ac.session_factory = Session
        yield ac
    app.dependency_overrides.clear()


@pytest.mark.anyio
async def test_crud_and_100k_speed(client):
    # Create, duplicate 409, soft delete, reuse email
    r1 = await client.post("/customers", json={"email": "a@test.com", "name": "Alice", "tags": ["vip"]})
    assert r1.status_code == 201
    assert (await client.post("/customers", json={"email": "a@test.com", "name": "Dup"})).status_code == 409
    assert (await client.delete(f"/customers/{r1.json()['id']}")).status_code == 204
    assert (await client.post("/customers", json={"email": "a@test.com", "name": "Alice2"})).status_code == 201

    # 100k benchmark (< 300 ms)
    async with client.session_factory() as s:
        rows = [{"email": f"u{i}@test.com", "name": f"User {i}", "attributes": {}} for i in range(100_000)]
        for i in range(0, 100_000, 10_000):
            await s.execute(insert(Customer), rows[i : i + 10_000])
        await s.commit()

    t0 = time.perf_counter()
    res = await client.get("/customers?limit=50&cursor=50000")
    assert res.status_code == 200 and (time.perf_counter() - t0) * 1000 < 300