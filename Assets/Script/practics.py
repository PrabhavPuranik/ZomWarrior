from datetime import datetime, timezone
from sqlalchemy import String, Boolean, DateTime, ForeignKey, JSON, Index, UniqueConstraint, text
from sqlalchemy.orm import Mapped, mapped_column, relationship
from app.database import Base


class Customer(Base):
    __tablename__ = "customers"

    id: Mapped[int] = mapped_column(primary_key=True)
    email: Mapped[str] = mapped_column(String(255))
    name: Mapped[str] = mapped_column(String(255))
    attributes: Mapped[dict] = mapped_column(JSON, default=dict)
    is_deleted: Mapped[bool] = mapped_column(Boolean, default=False)
    created_at: Mapped[datetime] = mapped_column(DateTime(timezone=True), default=lambda: datetime.now(timezone.utc))

    tags: Mapped[list["CustomerTag"]] = relationship(back_populates="customer", cascade="all, delete-orphan")
    consents: Mapped[list["CustomerConsent"]] = relationship(back_populates="customer", cascade="all, delete-orphan")

    __table_args__ = (
        Index("uq_active_email", "email", unique=True, sqlite_where=text("is_deleted = 0")),
        Index("ix_customer_cursor", "is_deleted", "id"),
    )


class CustomerTag(Base):
    __tablename__ = "customer_tags"
    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customers.id", ondelete="CASCADE"))
    tag: Mapped[str] = mapped_column(String(100), index=True)
    customer: Mapped["Customer"] = relationship(back_populates="tags")
    __table_args__ = (UniqueConstraint("customer_id", "tag"),)


class CustomerConsent(Base):
    __tablename__ = "customer_consents"
    id: Mapped[int] = mapped_column(primary_key=True)
    customer_id: Mapped[int] = mapped_column(ForeignKey("customers.id", ondelete="CASCADE"))
    channel: Mapped[str] = mapped_column(String(20))  # email, sms, push
    opted_in: Mapped[bool] = mapped_column(Boolean, default=True)
    customer: Mapped["Customer"] = relationship(back_populates="consents")
    __table_args__ = (UniqueConstraint("customer_id", "channel"),)