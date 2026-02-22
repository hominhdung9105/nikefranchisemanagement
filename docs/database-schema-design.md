# 🗄️ Database Schema Design — Nike Franchise Management

> **Kiến trúc:** Microservices + Clean Architecture (.NET 10)
> **Nguyên tắc:** Mỗi service có database riêng biệt. Mọi cross-service reference là **logic reference** — KHÔNG có FK vật lý giữa các database.

---

## 📑 Mục lục

1. [IAM Service](#1-iam-service)
2. [UserProfile Service](#2-userprofile-service)
3. [Product Service](#3-product-service)
4. [Policy Service](#4-policy-service)
5. [Inventory Service](#5-inventory-service)
6. [Order Service](#6-order-service)
7. [Payment Service](#7-payment-service)
8. [Loyalty Service](#8-loyalty-service)
9. [Supply Request Service](#9-supply-request-service)
10. [Reporting & Audit Service](#10-reporting--audit-service)
11. [Cross-Service Reference Map](#cross-service-reference-map)
12. [Enum Definitions](#enum-definitions)

---

## 1. IAM SERVICE

> Chỉ quản lý **định danh và quyền truy cập**. Không chứa thông tin profile người dùng.

### Users

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Username | nvarchar(50) | UNIQUE NOT NULL | |
| Email | nvarchar(255) | UNIQUE NOT NULL | |
| PasswordHash | nvarchar(500) | NOT NULL | |
| Status | tinyint | NOT NULL | Enum: `UserStatus` |
| FailedLoginAttempts | int | NOT NULL DEFAULT 0 | |
| LockoutEnd | datetime | NULL | |
| EmailOtpCode | nvarchar(10) | NULL | |
| EmailOtpExpiresAt | datetime | NULL | |
| EmailOtpVerified | bit | NOT NULL DEFAULT 0 | |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

### RefreshTokens

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| UserId | uuid | FK → Users.Id | |
| Token | nvarchar(500) | NOT NULL | |
| ExpiresAt | datetime | NOT NULL | |
| IsRevoked | bit | NOT NULL DEFAULT 0 | |
| CreatedAt | datetime | NOT NULL | |

### Roles

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Name | nvarchar(100) | UNIQUE NOT NULL | Admin, Manager, Staff, Customer |
| Description | nvarchar(500) | NULL | |
| CreatedAt | datetime | NOT NULL | |

### Permissions

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Code | varchar(100) | UNIQUE NOT NULL | e.g. `ORDER.CREATE` |
| Description | nvarchar(500) | NULL | |
| CreatedAt | datetime | NOT NULL | |

### UserRoles *(Junction)*

| Column | Type | Constraint |
|---|---|---|
| UserId | uuid | PK, FK → Users.Id |
| RoleId | uuid | PK, FK → Roles.Id |

### RolePermissions *(Junction)*

| Column | Type | Constraint |
|---|---|---|
| RoleId | uuid | PK, FK → Roles.Id |
| PermissionId | uuid | PK, FK → Permissions.Id |

### SecurityPolicies

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| MaxFailedLoginAttempts | int | NOT NULL | |
| LockoutMinutes | int | NOT NULL | |
| PasswordMinLength | int | NOT NULL | |

---

## 2. USERPROFILE SERVICE

> Quản lý thông tin cá nhân người dùng. `UserId` là mirror từ IAM — không có FK vật lý.

### UserProfiles *(ROOT)*

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| UserId | uuid | PK | Mirror từ IAM, không FK |
| FullName | nvarchar(100) | NOT NULL | |
| PhoneNumber | varchar(20) | NULL | |
| UserCategory | tinyint | NOT NULL | Enum: `UserCategory` |
| Status | tinyint | NOT NULL | Enum: `ProfileStatus` |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

**📌 Rules:**
- `1 UserId → 1 UserProfile` (1-1)
- Không có FK sang IAM database

### StaffProfiles

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| UserId | uuid | PK, FK → UserProfiles.UserId | |
| StoreId | uuid | NOT NULL | Reference sang Inventory.Stores |
| Position | tinyint | NOT NULL | Enum: `StaffPosition` |
| AssignedAt | datetime | NOT NULL | |

**📌 Rules:**
- Chỉ tồn tại khi `UserProfiles.UserCategory = 2 (Staff)`
- `StoreId` là cross-service reference, không FK vật lý

### CustomerProfiles

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| UserId | uuid | PK, FK → UserProfiles.UserId | |
| LoyaltyAccountId | uuid | NULL | Reference sang Loyalty.LoyaltyAccounts |
| DateOfBirth | date | NULL | |

**📌 Rules:**
- Chỉ tồn tại khi `UserProfiles.UserCategory = 1 (Customer)`
- `LoyaltyAccountId` là cross-service reference, không FK vật lý

### Addresses

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| UserId | uuid | FK → UserProfiles.UserId | |
| Label | nvarchar(50) | NULL | "Nhà riêng", "Văn phòng" |
| AddressLine | nvarchar(255) | NOT NULL | |
| Ward | nvarchar(100) | NULL | |
| District | nvarchar(100) | NULL | |
| City | nvarchar(100) | NOT NULL | |
| Province | nvarchar(100) | NULL | |
| PostalCode | varchar(20) | NULL | |
| Country | varchar(10) | NOT NULL DEFAULT 'VN' | |
| IsDefault | bit | NOT NULL DEFAULT 0 | |
| CreatedAt | datetime | NOT NULL | |

**📌 Rules:**
- Mỗi `UserId` có tối đa **1 bản ghi** với `IsDefault = 1`

---

## 3. PRODUCT SERVICE

> Quản lý catalog sản phẩm. Không chứa tồn kho.

### Categories

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Name | nvarchar(100) | NOT NULL | |
| ParentCategoryId | uuid | NULL, FK → Categories.Id | Self-reference |
| CreatedDate | datetime | NOT NULL | |
| LastModifiedDate | datetime | NULL | |

### Products

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Name | nvarchar(200) | NOT NULL | |
| Description | nvarchar(max) | NULL | |
| Code | varchar(50) | UNIQUE NOT NULL | Style Code / Material Number |
| Technology | nvarchar(100) | NULL | Air Max, React, Flyknit... |
| Gender | tinyint | NOT NULL | Enum: `ProductGender` |
| BasePrice | decimal(18,2) | NOT NULL | |
| Status | tinyint | NOT NULL DEFAULT 1 | Enum: `ProductStatus` |
| WarrantyPolicyId | uuid | NULL | Cross-service ref → Policy |
| ReturnPolicyId | uuid | NULL | Cross-service ref → Policy |
| CreatedDate | datetime | NOT NULL | |
| LastModifiedDate | datetime | NULL | |

### ProductCategoryMappings *(Junction — Many-to-Many)*

| Column | Type | Constraint |
|---|---|---|
| ProductId | uuid | PK, FK → Products.Id |
| CategoryId | uuid | PK, FK → Categories.Id |

### ProductVariants

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| ProductId | uuid | FK → Products.Id | |
| Color | nvarchar(50) | NOT NULL | |
| ColorCode | varchar(10) | NULL | HEX code, e.g. `#FF0000` |
| Size | varchar(20) | NOT NULL | |
| Sku | varchar(100) | UNIQUE NOT NULL | |
| CurrentPrice | decimal(18,2) | NOT NULL | Override BasePrice nếu khác |
| IsActive | bit | NOT NULL DEFAULT 1 | |
| IsLimitedEdition | bit | NOT NULL DEFAULT 0 | |
| CreatedDate | datetime | NOT NULL | |
| LastModifiedDate | datetime | NULL | |

**📌 Rule:** `ProductVariants` **không chứa** `InventoryQuantity` — tồn kho thuộc Inventory Service.

### ProductImages

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| ProductId | uuid | FK → Products.Id | |
| ProductVariantId | uuid | NULL, FK → ProductVariants.Id | NULL = ảnh chung cho tất cả variants |
| Url | nvarchar(500) | NOT NULL | |
| AltText | nvarchar(200) | NULL | |
| IsMain | bit | NOT NULL DEFAULT 0 | |
| SortOrder | int | NOT NULL DEFAULT 0 | |
| CreatedDate | datetime | NOT NULL | |
| LastModifiedDate | datetime | NULL | |

**📌 Rules:**
- `ProductVariantId = NULL` → ảnh hiển thị chung cho toàn bộ variants
- `ProductVariantId ≠ NULL` → ảnh riêng của variant đó

---

## 4. POLICY SERVICE

> Quản lý các chính sách bảo hành, đổi trả, khuyến mãi, loyalty.

### Policies

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Type | tinyint | NOT NULL | Enum: `PolicyType` |
| Name | nvarchar(200) | NOT NULL | |
| Content | nvarchar(max) | NOT NULL | Nội dung đầy đủ |
| Version | int | NOT NULL DEFAULT 1 | |
| EffectiveDate | date | NOT NULL | |
| ExpiryDate | date | NULL | NULL = không hết hạn |
| IsActive | bit | NOT NULL DEFAULT 1 | |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

### PolicyRules

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| PolicyId | uuid | FK → Policies.Id | |
| RuleKey | varchar(100) | NOT NULL | e.g. `MAX_RETURN_DAYS` |
| RuleValue | nvarchar(500) | NOT NULL | e.g. `30` |
| CreatedAt | datetime | NOT NULL | |

**📌 Rule:** `UNIQUE(PolicyId, RuleKey)` — không trùng key trong cùng 1 policy.

---

## 5. INVENTORY SERVICE

> Quản lý kho hàng và cửa hàng. Master data cho `StoreId`.

### Stores

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Name | nvarchar(200) | NOT NULL | |
| AddressLine | nvarchar(255) | NOT NULL | |
| City | nvarchar(100) | NOT NULL | |
| Phone | varchar(20) | NULL | |
| Email | varchar(255) | NULL | |
| ManagerUserId | uuid | NULL | Cross-service ref → IAM.Users |
| IsActive | bit | NOT NULL DEFAULT 1 | |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

### Inventories

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| StoreId | uuid | FK → Stores.Id | |
| ProductVariantId | uuid | NOT NULL | Cross-service ref → Product |
| Quantity | int | NOT NULL DEFAULT 0 | Tổng số lượng |
| ReservedQuantity | int | NOT NULL DEFAULT 0 | Đã đặt, chưa xuất kho |
| LowStockThreshold | int | NOT NULL DEFAULT 5 | Ngưỡng cảnh báo tồn kho thấp |
| UpdatedAt | datetime | NOT NULL | |

**📌 Constraints:**
- `UNIQUE(StoreId, ProductVariantId)`
- `Quantity >= 0`, `ReservedQuantity >= 0`
- **Available = Quantity − ReservedQuantity**

### InventoryTransactions

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| StoreId | uuid | FK → Stores.Id | |
| ProductVariantId | uuid | NOT NULL | Cross-service ref → Product |
| TransactionType | tinyint | NOT NULL | Enum: `InventoryTransactionType` |
| Quantity | int | NOT NULL | Luôn dương — type xác định chiều |
| ReferenceType | varchar(50) | NULL | `ORDER`, `SUPPLY_REQUEST`, `MANUAL` |
| ReferenceId | uuid | NULL | OrderId hoặc SupplyRequestId |
| Note | nvarchar(500) | NULL | |
| CreatedBy | uuid | NOT NULL | Cross-service ref → IAM.Users |
| CreatedAt | datetime | NOT NULL | |

---

## 6. ORDER SERVICE

> Quản lý toàn bộ vòng đời đơn hàng. Dùng **snapshot pattern** cho dữ liệu từ service khác.

### Orders

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Code | varchar(50) | UNIQUE NOT NULL | e.g. `ORD-20260201-0001` |
| CustomerId | uuid | NOT NULL | Cross-service ref → UserProfile |
| StoreId | uuid | NOT NULL | Cross-service ref → Inventory.Stores |
| OrderType | tinyint | NOT NULL | Enum: `OrderType` |
| Status | tinyint | NOT NULL | Enum: `OrderStatus` |
| PaymentStatus | tinyint | NOT NULL | Enum: `PaymentStatus` |
| SubTotal | decimal(18,2) | NOT NULL | |
| DiscountAmount | decimal(18,2) | NOT NULL DEFAULT 0 | |
| TotalAmount | decimal(18,2) | NOT NULL | |
| ShipAddressLine | nvarchar(255) | NULL | Snapshot địa chỉ giao hàng |
| ShipCity | nvarchar(100) | NULL | Snapshot |
| ShipPostalCode | varchar(20) | NULL | Snapshot |
| RecipientName | nvarchar(100) | NULL | Snapshot |
| RecipientPhone | varchar(20) | NULL | Snapshot |
| Note | nvarchar(500) | NULL | |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

**📌 Rule Snapshot:** Địa chỉ giao hàng được copy tại thời điểm đặt hàng. Không FK sang UserProfile.Addresses.

### OrderItems

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| OrderId | uuid | FK → Orders.Id | |
| ProductVariantId | uuid | NOT NULL | Cross-service ref → Product |
| ProductName | nvarchar(200) | NOT NULL | **Snapshot** tên sản phẩm |
| Sku | varchar(100) | NOT NULL | **Snapshot** SKU |
| UnitPrice | decimal(18,2) | NOT NULL | **Snapshot** giá tại thời điểm đặt |
| Quantity | int | NOT NULL | |
| DiscountAmount | decimal(18,2) | NOT NULL DEFAULT 0 | |
| TotalPrice | decimal(18,2) | NOT NULL | `(UnitPrice − Discount) × Quantity` |

### ReturnRequests

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| OrderId | uuid | FK → Orders.Id | |
| CustomerId | uuid | NOT NULL | Cross-service ref → UserProfile |
| Status | tinyint | NOT NULL | Enum: `ReturnRequestStatus` |
| Reason | nvarchar(500) | NOT NULL | |
| RefundAmount | decimal(18,2) | NULL | Xác định sau khi duyệt |
| VerifiedBy | uuid | NULL | Cross-service ref → IAM.Users |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

### ReturnRequestItems

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| ReturnRequestId | uuid | FK → ReturnRequests.Id | |
| OrderItemId | uuid | FK → OrderItems.Id | |
| Quantity | int | NOT NULL | |
| Reason | nvarchar(500) | NULL | |

### OrderStatusHistories

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| OrderId | uuid | FK → Orders.Id | |
| FromStatus | tinyint | NOT NULL | Enum: `OrderStatus` |
| ToStatus | tinyint | NOT NULL | Enum: `OrderStatus` |
| Note | nvarchar(500) | NULL | |
| ChangedBy | uuid | NOT NULL | Cross-service ref → IAM.Users |
| CreatedAt | datetime | NOT NULL | |

---

## 7. PAYMENT SERVICE

> Quản lý giao dịch thanh toán và hoàn tiền.

### Payments

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| OrderId | uuid | NOT NULL | Cross-service ref → Order.Orders |
| Method | tinyint | NOT NULL | Enum: `PaymentMethod` |
| Amount | decimal(18,2) | NOT NULL | |
| TransactionCode | varchar(200) | NULL | Mã từ cổng thanh toán |
| Status | tinyint | NOT NULL | Enum: `PaymentTransactionStatus` |
| GatewayResponse | nvarchar(max) | NULL | JSON raw response |
| PaidAt | datetime | NULL | Thời điểm thanh toán thành công |
| CreatedAt | datetime | NOT NULL | |

### Refunds

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| PaymentId | uuid | FK → Payments.Id | |
| ReturnRequestId | uuid | NOT NULL | Cross-service ref → Order.ReturnRequests |
| Amount | decimal(18,2) | NOT NULL | |
| Reason | nvarchar(500) | NOT NULL | |
| Status | tinyint | NOT NULL | Enum: `RefundStatus` |
| ProcessedAt | datetime | NULL | |
| CreatedAt | datetime | NOT NULL | |

---

## 8. LOYALTY SERVICE

> Quản lý điểm thưởng và hạng thành viên khách hàng.

### LoyaltyTiers

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Name | nvarchar(100) | NOT NULL | Bronze, Silver, Gold, Platinum |
| MinSpending | decimal(18,2) | NOT NULL | Tổng chi tiêu tối thiểu để đạt hạng |
| PointMultiplier | decimal(5,2) | NOT NULL DEFAULT 1.0 | Hệ số nhân điểm |
| Benefits | nvarchar(max) | NULL | JSON mô tả quyền lợi |
| IsActive | bit | NOT NULL DEFAULT 1 | |
| SortOrder | int | NOT NULL DEFAULT 0 | |

### LoyaltyAccounts

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| CustomerId | uuid | UNIQUE NOT NULL | Cross-service ref → UserProfile |
| TierId | uuid | FK → LoyaltyTiers.Id | |
| CurrentPoints | int | NOT NULL DEFAULT 0 | Điểm hiện có (có thể dùng) |
| TotalEarnedPoints | int | NOT NULL DEFAULT 0 | Tổng điểm tích lũy cả đời |
| TotalSpent | decimal(18,2) | NOT NULL DEFAULT 0 | Tổng chi tiêu (dùng để tính hạng) |
| CreatedAt | datetime | NOT NULL | |
| UpdatedAt | datetime | NULL | |

**📌 Rules:**
- `CurrentPoints` có thể giảm khi Redeem hoặc Expire
- `TotalEarnedPoints` chỉ tăng — không bao giờ giảm
- Hạng tự động nâng cấp khi `TotalSpent` vượt `LoyaltyTiers.MinSpending`

### PointTransactions

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| AccountId | uuid | FK → LoyaltyAccounts.Id | |
| OrderId | uuid | NULL | Cross-service ref → Order.Orders |
| Type | tinyint | NOT NULL | Enum: `PointTransactionType` |
| Points | int | NOT NULL | Luôn dương — type xác định chiều |
| BalanceAfter | int | NOT NULL | Snapshot số dư sau giao dịch |
| Description | nvarchar(200) | NULL | |
| CreatedAt | datetime | NOT NULL | |

---

## 9. SUPPLY REQUEST SERVICE

> Quản lý phiếu yêu cầu nhập hàng từ cửa hàng.

### SupplyRequests

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| Code | varchar(50) | UNIQUE NOT NULL | e.g. `SR-20260201-0001` |
| StoreId | uuid | NOT NULL | Cross-service ref → Inventory.Stores |
| RequesterId | uuid | NOT NULL | Cross-service ref → IAM.Users (Staff) |
| Status | tinyint | NOT NULL | Enum: `SupplyRequestStatus` |
| ApprovedBy | uuid | NULL | Cross-service ref → IAM.Users (Manager) |
| RejectedBy | uuid | NULL | Cross-service ref → IAM.Users (Manager) |
| RejectReason | nvarchar(500) | NULL | |
| RequestedAt | datetime | NOT NULL | |
| ApprovedAt | datetime | NULL | |
| UpdatedAt | datetime | NULL | |

### SupplyRequestItems

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| RequestId | uuid | FK → SupplyRequests.Id | |
| ProductVariantId | uuid | NOT NULL | Cross-service ref → Product |
| RequestedQuantity | int | NOT NULL | |
| ApprovedQuantity | int | NULL | NULL cho đến khi được duyệt |
| Note | nvarchar(500) | NULL | |

---

## 10. REPORTING & AUDIT SERVICE

> Ghi nhật ký hệ thống bất biến cho mục đích kiểm toán.

### AuditLogs

| Column | Type | Constraint | Ghi chú |
|---|---|---|---|
| Id | uuid | PK | |
| ServiceName | varchar(100) | NOT NULL | `IAM`, `Order`, `Inventory`... |
| Action | varchar(100) | NOT NULL | `USER.CREATED`, `ORDER.STATUS_CHANGED`... |
| EntityType | varchar(100) | NOT NULL | `User`, `Order`, `Inventory`... |
| EntityId | uuid | NULL | |
| UserId | uuid | NULL | NULL nếu là system action |
| OldData | nvarchar(max) | NULL | JSON snapshot trước thay đổi |
| NewData | nvarchar(max) | NULL | JSON snapshot sau thay đổi |
| IpAddress | varchar(45) | NULL | IPv4 hoặc IPv6 |
| UserAgent | nvarchar(500) | NULL | |
| CreatedAt | datetime | NOT NULL | |

**📌 Rules:**
- Bảng này là **append-only** — không UPDATE, không DELETE
- Mỗi service tự ghi vào database Audit riêng hoặc publish event

---

## Cross-Service Reference Map

```
┌─────────────────────────────────────────────────────────────────────┐
│                    CROSS-SERVICE REFERENCES                          │
│              (Logic references — NO physical FK)                    │
└─────────────────────────────────────────────────────────────────────┘

IAM ──────────────────────────→ UserProfile    (UserId mirror)
IAM ──────────────────────────→ Inventory      (ManagerUserId trong Stores)

UserProfile ──────────────────→ Inventory      (StoreId trong StaffProfiles)
UserProfile ──────────────────→ Loyalty        (LoyaltyAccountId trong CustomerProfiles)

Product ──────────────────────→ Policy         (WarrantyPolicyId, ReturnPolicyId)

Inventory ────────────────────→ Product        (ProductVariantId trong Inventories, Transactions)
Inventory ────────────────────→ IAM            (CreatedBy trong Transactions)

Order ────────────────────────→ UserProfile    (CustomerId)
Order ────────────────────────→ Inventory      (StoreId)
Order ────────────────────────→ Product        (ProductVariantId snapshot trong OrderItems)
Order ────────────────────────→ IAM            (VerifiedBy, ChangedBy)

Payment ──────────────────────→ Order          (OrderId trong Payments)
Payment ──────────────────────→ Order          (ReturnRequestId trong Refunds)

Loyalty ──────────────────────→ UserProfile    (CustomerId trong LoyaltyAccounts)
Loyalty ──────────────────────→ Order          (OrderId trong PointTransactions)

SupplyRequest ────────────────→ Inventory      (StoreId)
SupplyRequest ────────────────→ Product        (ProductVariantId)
SupplyRequest ────────────────→ IAM            (RequesterId, ApprovedBy, RejectedBy)

AuditLogs ────────────────────→ Tất cả         (EntityId, UserId)
```

---

## Enum Definitions

```csharp
// IAM Service
enum UserStatus        { Inactive = 0, Active = 1, Locked = 2 }

// UserProfile Service
enum UserCategory      { Customer = 1, Staff = 2 }
enum ProfileStatus     { Active = 1, Suspended = 2 }
enum StaffPosition     { StoreManager = 1, SaleStaff = 2 }

// Product Service
enum ProductGender     { Unisex = 0, Men = 1, Women = 2, Kids = 3 }
enum ProductStatus     { Active = 1, Discontinued = 2 }

// Policy Service
enum PolicyType        { Warranty = 1, Return = 2, Discount = 3, Loyalty = 4 }

// Inventory Service
enum InventoryTransactionType
{
    Import = 1,     // Nhập kho
    Export = 2,     // Xuất kho
    Adjustment = 3, // Điều chỉnh thủ công
    Reserve = 4,    // Đặt giữ hàng (khi tạo Order)
    Release = 5     // Giải phóng hàng giữ (khi hủy Order)
}

// Order Service
enum OrderType         { Online = 1, InStore = 2 }
enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    ReadyForPickup = 4,
    Shipped = 5,
    Delivered = 6,
    Cancelled = 7,
    ReturnRequested = 8,
    Returned = 9
}
enum PaymentStatus     { Pending = 1, Paid = 2, PartiallyRefunded = 3, FullyRefunded = 4 }
enum ReturnRequestStatus { Pending = 1, Approved = 2, Rejected = 3, Completed = 4 }

// Payment Service
enum PaymentMethod     { Cash = 1, Card = 2, VNPay = 3, Momo = 4, BankTransfer = 5 }
enum PaymentTransactionStatus { Pending = 1, Success = 2, Failed = 3, Cancelled = 4 }
enum RefundStatus      { Pending = 1, Processed = 2, Failed = 3 }

// Loyalty Service
enum PointTransactionType { Earn = 1, Redeem = 2, Expire = 3, Adjust = 4 }

// SupplyRequest Service
enum SupplyRequestStatus
{
    Draft = 1,
    Submitted = 2,
    Approved = 3,
    Rejected = 4,
    Fulfilled = 5
}
```

---

## Design Decisions

| Quyết định | Lý do |
|---|---|
| Không FK giữa các database | Mỗi service deploy độc lập, tránh distributed transactions |
| Snapshot pattern trong OrderItems | Giá/tên sản phẩm có thể thay đổi — Order phải giữ nguyên giá trị gốc |
| Snapshot địa chỉ trong Orders | Người dùng có thể xóa địa chỉ sau khi đặt hàng |
| `UserCategory` / `Status` dùng `int` | Type-safe, index nhanh hơn string, tiết kiệm storage |
| `InventoryQuantity` tách khỏi Product | SRP — Product không nên biết tồn kho |
| `Stores` là master data của Inventory | StoreId được dùng ở nhiều services, cần 1 nguồn sự thật |
| `TotalEarnedPoints` tách với `CurrentPoints` | Hạng thành viên dựa trên tổng tích lũy, không phải số dư hiện tại |
| `AuditLogs` là append-only | Tính bất biến — không ai được sửa/xóa lịch sử |
| `BalanceAfter` trong PointTransactions | Snapshot giúp reconstruct lịch sử điểm mà không cần tính lại |
| `ProductCategoryMappings` many-to-many | 1 sản phẩm có thể thuộc nhiều danh mục |

---

*Last updated: 2026-02-07*
*Version: 2.0 — Full redesign*
