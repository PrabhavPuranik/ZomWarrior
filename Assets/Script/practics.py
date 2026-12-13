from typing import Literal
from fastapi import APIRouter, Depends, Query
from sqlalchemy.ext.asyncio import AsyncSession
from app.database import get_db
from app.schemas import CustomerCreate, CustomerUpdate, ConsentItem, CustomerOut, CustomerListOut
from app.services import customer_service

router = APIRouter(prefix="/customers", tags=["Customers"])


@router.post("", response_model=CustomerOut, status_code=201)
async def create(payload: CustomerCreate, db: AsyncSession = Depends(get_db)):
    return await customer_service.create_customer(db, payload)


@router.get("", response_model=CustomerListOut)
async def get_all(
    search: str | None = None,
    tag: str | None = None,
    sort: Literal["asc", "desc"] = "desc",
    cursor: int | None = None,
    limit: int = Query(20, ge=1, le=100),
    db: AsyncSession = Depends(get_db),
):
    return await customer_service.list_customers(db, search, tag, sort, cursor, limit)


@router.get("/{customer_id}", response_model=CustomerOut)
async def get_one(customer_id: int, db: AsyncSession = Depends(get_db)):
    return customer_service.to_dict(await customer_service.get_customer(db, customer_id))


@router.patch("/{customer_id}", response_model=CustomerOut)
async def update(customer_id: int, payload: CustomerUpdate, db: AsyncSession = Depends(get_db)):
    return await customer_service.update_customer(db, customer_id, payload)


@router.delete("/{customer_id}", status_code=204)
async def delete(customer_id: int, db: AsyncSession = Depends(get_db)):
    await customer_service.delete_customer(db, customer_id)


@router.put("/{customer_id}/consents", response_model=CustomerOut)
async def update_consent(customer_id: int, payload: ConsentItem, db: AsyncSession = Depends(get_db)):
    return await customer_service.set_consent(db, customer_id, payload)