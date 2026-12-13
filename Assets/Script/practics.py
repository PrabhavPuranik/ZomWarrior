from datetime import datetime
from typing import Literal
from pydantic import BaseModel, EmailStr

Channel = Literal["email", "sms", "push"]


class ConsentItem(BaseModel):
    channel: Channel
    opted_in: bool


class CustomerCreate(BaseModel):
    email: EmailStr
    name: str
    attributes: dict = {}
    tags: list[str] = []
    consents: list[ConsentItem] = []


class CustomerUpdate(BaseModel):
    email: EmailStr | None = None
    name: str | None = None
    attributes: dict | None = None
    tags: list[str] | None = None


class CustomerOut(BaseModel):
    id: int
    email: str
    name: str
    attributes: dict
    created_at: datetime
    tags: list[str]
    consents: list[ConsentItem]


class CustomerListOut(BaseModel):
    items: list[CustomerOut]
    next_cursor: int | None