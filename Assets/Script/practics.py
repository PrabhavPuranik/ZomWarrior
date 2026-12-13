from fastapi import HTTPException
from sqlalchemy import select, or_
from sqlalchemy.exc import IntegrityError
from sqlalchemy.ext.asyncio import AsyncSession
from sqlalchemy.orm import selectinload
from app.models import Customer, CustomerTag, CustomerConsent
from app.schemas import CustomerCreate, CustomerUpdate, ConsentItem


def to_dict(c: Customer) -> dict:
    return {
        "id": c.id,
        "email": c.email,
        "name": c.name,
        "attributes": c.attributes,
        "created_at": c.created_at,
        "tags": [t.tag for t in c.tags],
        "consents": [{"channel": x.channel, "opted_in": x.opted_in} for x in c.consents],
    }


async def get_customer(db: AsyncSession, customer_id: int) -> Customer:
    q = (
        select(Customer)
        .where(Customer.id == customer_id, Customer.is_deleted == False)
        .options(selectinload(Customer.tags), selectinload(Customer.consents))
    )
    customer = (await db.execute(q)).scalar_one_or_none()
    if not customer:
        raise HTTPException(404, "Customer not found")
    return customer


async def create_customer(db: AsyncSession, data: CustomerCreate) -> dict:
    c = Customer(email=data.email.lower(), name=data.name, attributes=data.attributes)
    c.tags = [CustomerTag(tag=t.lower()) for t in set(data.tags)]

    given = {x.channel: x.opted_in for x in data.consents}
    c.consents = [CustomerConsent(channel=ch, opted_in=given.get(ch, True)) for ch in ("email", "sms", "push")]

    db.add(c)
    try:
        await db.flush()
    except IntegrityError:
        await db.rollback()
        raise HTTPException(409, "Email already exists")

    return to_dict(await get_customer(db, c.id))


async def list_customers(db: AsyncSession, search: str | None, tag: str | None, sort: str, cursor: int | None, limit: int):
    q = select(Customer).where(Customer.is_deleted == False).options(selectinload(Customer.tags), selectinload(Customer.consents))

    if search:
        q = q.where(or_(Customer.name.ilike(f"%{search}%"), Customer.email.ilike(f"%{search}%")))
    if tag:
        q = q.join(CustomerTag).where(CustomerTag.tag == tag.lower())
    if cursor:
        q = q.where(Customer.id < cursor if sort == "desc" else Customer.id > cursor)

    q = q.order_by(Customer.id.desc() if sort == "desc" else Customer.id.asc()).limit(limit + 1)
    rows = list((await db.execute(q)).scalars().unique().all())

    has_more = len(rows) > limit
    items = rows[:limit]
    return {"items": [to_dict(x) for x in items], "next_cursor": items[-1].id if has_more else None}


async def update_customer(db: AsyncSession, customer_id: int, data: CustomerUpdate) -> dict:
    c = await get_customer(db, customer_id)
    if data.email is not None:
        c.email = data.email.lower()
    if data.name is not None:
        c.name = data.name
    if data.attributes is not None:
        c.attributes = data.attributes
    if data.tags is not None:
        c.tags = [CustomerTag(tag=t.lower()) for t in set(data.tags)]

    try:
        await db.flush()
    except IntegrityError:
        await db.rollback()
        raise HTTPException(409, "Email already exists")
    return to_dict(c)


async def delete_customer(db: AsyncSession, customer_id: int):
    c = await get_customer(db, customer_id)
    c.is_deleted = True


async def set_consent(db: AsyncSession, customer_id: int, data: ConsentItem) -> dict:
    c = await get_customer(db, customer_id)
    for item in c.consents:
        if item.channel == data.channel:
            item.opted_in = data.opted_in
    await db.flush()
    return to_dict(c)