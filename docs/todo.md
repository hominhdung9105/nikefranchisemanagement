# Nike Franchise Management System — Project TODO

> **Mục tiêu cuối cùng:** Một hệ thống microservice hoàn chỉnh, deploy được bằng `docker compose up`,
> có đầy đủ API + Frontend React SPA để mọi actor trong Use Case Diagram có thể thực hiện
> các nghiệp vụ của mình như một dự án franchise thực tế.

---

## Trạng thái hiện tại (Baseline)

| Service | Trạng thái | Ghi chú |
|---|---|---|
| IAM Service | ✅ Hoàn chỉnh cơ bản | JWT RS256, OTP, Refresh Token, RBAC |
| Product Service | ⚠️ Cần fix | Thiếu `IsActive`/`Status`, `InventoryQuantity` sai chỗ |
| UserProfile Service | ⚠️ Dang dở | Có `Class1.cs` placeholder, thiếu avatar/Cloudinary |
| API Gateway (YARP) | ⚠️ Cần fix | Hardcode localhost, thiếu route cho services mới |
| Order Service | ❌ Chưa có | — |
| Inventory Service | ❌ Chưa có | — |
| Payment Service | ❌ Chưa có | — |
| Loyalty & Promotion | ❌ Chưa có | — |
| Notification Service | ❌ Chưa có | — |
| Reporting Service | ❌ Chưa có | — |
| React Frontend | ❌ Chưa có | — |
| Docker / CI-CD | ❌ Chưa có | — |

---

## PHASE 1 — Foundation Hardening
> Mục tiêu: Toàn bộ code hiện tại sạch, nhất quán, và chạy được bằng Docker.

---

### Task 1 — Fix & Refactor IAM Service

**Mô tả:** Loại bỏ magic string, implement các tính năng còn thiếu trong sơ đồ Use Case.

**Công việc cụ thể:**
- [ ] Tạo `UserStatus` enum (`Active`, `Inactive`, `Locked`, `Banned`) thay thế magic string `"Active"` trong `AuthService`
- [ ] Tạo `UserStatusExtensions` để convert enum ↔ string cho EF mapping
- [ ] Implement `ForgotPasswordAsync` + `ResetPasswordAsync` cho use case **UC: Recover Forgotten Password** (gửi OTP reset qua email, tương tự flow verify OTP hiện có)
- [ ] Tạo `ISecurityPolicyService` + `SecurityPolicyService` để đọc/cập nhật `SecurityPolicy` từ DB (max failed attempts, lockout minutes, password min length) — entity đã có nhưng chưa được dùng
- [ ] Áp dụng `SecurityPolicy` vào logic lockout trong `LoginAsync` (hiện đang hardcode)
- [ ] Thêm endpoint `GET /api/user/me` để lấy thông tin user hiện tại từ JWT claims
- [ ] Dọn `Class1.cs` nếu còn trong project IAM

**Acceptance Criteria:**
- [ ] `UserStatus` enum được dùng xuyên suốt, không còn magic string nào
- [ ] `POST /api/auth/forgot-password` → gửi email OTP reset password thành công
- [ ] `POST /api/auth/reset-password` → đặt lại password bằng OTP hợp lệ thành công
- [ ] `GET /api/security-policy` trả về config hiện tại; `PUT /api/security-policy` cập nhật được
- [ ] `LoginAsync` đọc `MaxFailedLoginAttempts` và `LockoutMinutes` từ DB, không hardcode
- [ ] Tất cả unit test IAM pass, build không warning

---

### Task 2 — Fix & Hoàn thiện Product Service

**Mô tả:** Product Service hiện thiếu `IsActive`/`Status` (vi phạm BR-01 trong SRS) và đang lưu `InventoryQuantity` sai chỗ trong `ProductVariant`.

**Công việc cụ thể:**
- [ ] Thêm `IsActive` (bool) vào `Product` entity và `BaseEntity` làm default `true`
- [ ] Thêm `Status` enum (`Active`, `Inactive`, `Discontinued`) vào `Product` entity
- [ ] **Xóa `InventoryQuantity` khỏi `ProductVariant`** — trường này thuộc về Inventory Service (Task 6), Product Service chỉ quản lý catalog, không quản lý tồn kho
- [ ] Tạo EF migration cho 2 thay đổi trên
- [ ] Cập nhật tất cả repository queries để mặc định chỉ trả về product `IsActive = true` (áp dụng global query filter trong DbContext)
- [ ] Thêm `GET /api/product?isActive=false` với guard (chỉ Admin/HQ Product Manager mới thấy inactive product)
- [ ] Thêm `PATCH /api/product/{id}/status` để Admin/HQ thay đổi trạng thái product
- [ ] Thêm `GET /api/product/search?q={term}&category={}&gender={}&minPrice={}&maxPrice={}` — endpoint search đầy đủ filter cho **UC-C09 Search Product**
- [ ] Thêm `GET /api/category/tree` trả về category hierarchy (Men > Shoe > Air Max...)

**Acceptance Criteria:**
- [ ] `GET /api/product` không trả về product `IsActive = false`
- [ ] `ProductVariant` không còn `InventoryQuantity`, migration chạy thành công
- [ ] Search API trả về kết quả trong ≤ 2 giây với ít nhất filter: `q`, `categoryId`, `gender`, `minPrice`, `maxPrice`, `technology`
- [ ] `PATCH /api/product/{id}/status` với body `{ "status": "Inactive" }` hoạt động đúng
- [ ] Category tree API trả về nested structure JSON đúng hierarchy

---

### Task 3 — Hoàn thiện UserProfile Service

**Mô tả:** UserProfile Service còn dang dở, thiếu avatar, preferences, và chưa được đánh đầy đủ.

**Công việc cụ thể:**
- [ ] Xóa `Class1.cs` trong `UserProfile.Domain`
- [ ] Thêm `AvatarUrl` (string?) vào `Profile` entity
- [ ] Thêm `Preferences` (JSON string hoặc separate entity: `SizePreference`, `StylePreference`) vào `CustomerProfile`
- [ ] Thêm `Address` entity liên kết với `Profile` (FullAddress, City, District, PostalCode, IsDefault)
- [ ] Tích hợp **Cloudinary**: upload ảnh avatar, lưu URL, xóa ảnh cũ khi update
- [ ] Implement `GET /api/userProfile/{userId}` (public info)
- [ ] Implement `PUT /api/userProfile/{userId}` (update full name, phone, date of birth, preferences)
- [ ] Implement `POST /api/userProfile/{userId}/avatar` (upload avatar → Cloudinary)
- [ ] Implement `GET /api/userProfile/{userId}/addresses` + `POST` + `PUT` + `DELETE` (quản lý địa chỉ giao hàng)
- [ ] Tạo `StoreService` stub: `GET /api/store` và `GET /api/store/{id}` (list store locations) — dùng bởi `StaffProfile.StoreId`

**Acceptance Criteria:**
- [ ] `POST /api/userProfile/{userId}/avatar` với file ảnh → trả về Cloudinary URL, profile được update
- [ ] `PUT /api/userProfile/{userId}` update đầy đủ thông tin cá nhân thành công
- [ ] Customer có thể thêm/sửa/xóa địa chỉ, có đúng 1 địa chỉ `IsDefault = true`
- [ ] Build clean, không còn `Class1.cs`, không warning

---

### Task 4 — Setup Docker & Infrastructure

**Mô tả:** Toàn bộ services phải chạy được bằng một lệnh `docker compose up`.

**Công việc cụ thể:**
- [ ] Tạo `Dockerfile` cho từng service: `IAM.API`, `Product.API`, `UserProfile.API`, `YarpApiGateway`
  - Multi-stage build: `dotnet restore` → `dotnet publish` → runtime image
  - Base image: `mcr.microsoft.com/dotnet/aspnet:10.0`
- [ ] Tạo `docker-compose.yml` ở root với các container:
  - `iam-db` — SQL Server hoặc PostgreSQL
  - `product-db` — SQL Server hoặc PostgreSQL
  - `userprofile-db` — SQL Server hoặc PostgreSQL
  - `rabbitmq` — RabbitMQ 3 với Management UI (port 15672)
  - `iam-api` — IAM.API
  - `product-api` — Product.API
  - `userprofile-api` — UserProfile.API
  - `api-gateway` — YarpApiGateway
- [ ] Tạo `.env.example` với tất cả biến môi trường cần thiết (DB connection strings, JWT keys, Cloudinary, SMTP, RabbitMQ)
- [ ] Cập nhật `appsettings.json` của tất cả services đọc config từ env vars (`${DB_CONNECTION}`, `${RABBITMQ_HOST}`...)
- [ ] **Fix API Gateway**: thay `localhost:port` bằng Docker service names (`http://iam-api`, `http://product-api`...)
- [ ] Thêm health check endpoint `GET /health` cho mỗi service (dùng `Microsoft.AspNetCore.Diagnostics.HealthChecks`)
- [ ] Thêm `depends_on` + `healthcheck` trong docker-compose để services chờ DB sẵn sàng trước khi start
- [ ] Tạo `docker-compose.override.yml` cho môi trường dev (port mapping, volume mount)
- [ ] EF Core auto-migration khi service start (hoặc migration container riêng)
- [ ] Tạo `Makefile` với các lệnh: `make up`, `make down`, `make logs`, `make migrate`

**Acceptance Criteria:**
- [ ] `docker compose up --build` từ thư mục root chạy thành công, không lỗi
- [ ] `GET http://localhost:5000/api/auth/ping` (qua gateway) trả về 200
- [ ] `GET http://localhost:5000/api/product` (qua gateway) trả về danh sách product
- [ ] RabbitMQ Management UI accessible tại `http://localhost:15672`
- [ ] Mỗi service `GET /health` trả về `{"status": "Healthy"}`
- [ ] Sau `docker compose down -v` rồi `up` lại, data không bị mất (persistent volumes)

---

## PHASE 2 — Core Business Services
> Mục tiêu: Customer có thể duyệt sản phẩm, đặt hàng. Staff có thể xử lý tồn kho.

---

### Task 5 — Order Service

**Mô tả:** Service quản lý toàn bộ vòng đời đơn hàng, từ giỏ hàng đến giao hàng.

**Domain Entities:**
```
Cart
  - Id, CustomerId, CreatedAt, UpdatedAt, Status (Active/Checked-out)
  - Items: CartItem[]

CartItem
  - Id, CartId, ProductId, ProductVariantId, Quantity, UnitPrice, SavedForLater

Order
  - Id, CustomerId, StoreId (null = online), OrderCode, Status
  - Status: Pending, Confirmed, Processing, Shipped, Delivered, Cancelled, Refund-Requested
  - Type: Online | InStore
  - ShippingAddressId, Notes, CreatedAt, UpdatedAt

OrderItem
  - Id, OrderId, ProductId, ProductVariantId, ProductName, SkuCode
  - Quantity, UnitPrice, Discount, Subtotal

OrderStatusHistory
  - Id, OrderId, FromStatus, ToStatus, ChangedBy, ChangedAt, Note
```

**Công việc cụ thể:**
- [ ] Tạo solution structure: `Order.Domain`, `Order.Application`, `Order.Infrastructure`, `Order.API`
- [ ] Implement domain entities như trên
- [ ] **Cart APIs:**
  - `GET /api/cart` — lấy giỏ hàng hiện tại của customer (từ JWT)
  - `POST /api/cart/items` — thêm item vào giỏ (**UC-C04 Add Product to Cart**)
  - `PUT /api/cart/items/{itemId}` — cập nhật số lượng (**UC: Update Item Quantity**)
  - `DELETE /api/cart/items/{itemId}` — xóa item (**UC: Remove Item from Cart**)
  - `PATCH /api/cart/items/{itemId}/save-for-later` — lưu wishlist (**UC: Save for Later**)
- [ ] **Order APIs:**
  - `POST /api/order/checkout` — đặt hàng online từ giỏ, validate stock qua Inventory Service (**UC: Place Order Online**)
  - `POST /api/order/instore` — tạo đơn bán trực tiếp (Staff dùng) (**UC: Process In-Store Purchase**)
  - `GET /api/order` — lịch sử đơn hàng của customer (**UC-C12 View Order History**)
  - `GET /api/order/{id}` — chi tiết đơn hàng + timeline
  - `POST /api/order/{id}/cancel` — huỷ đơn (**UC: Cancel Order**)
  - `GET /api/order/{id}/track` — theo dõi vận chuyển (**UC: Track Order & Delivery**)
  - `PUT /api/order/{id}/status` — Staff/Manager cập nhật trạng thái đơn
- [ ] **Event Publishing** (RabbitMQ):
  - Publish `OrderPlaced` event → Inventory Service consume để trừ tồn kho
  - Publish `OrderPlaced` event → Notification Service consume để gửi email xác nhận
  - Publish `OrderCancelled` event → Inventory Service consume để hoàn tồn kho
  - Publish `OrderDelivered` event → Loyalty Service consume để cộng điểm
- [ ] Tích hợp call tới Inventory Service để **kiểm tra tồn kho** trước khi confirm đơn (sync HTTP hoặc query)
- [ ] Thêm `Order.API` vào docker-compose và YARP gateway

**Acceptance Criteria:**
- [ ] Customer thêm sản phẩm vào giỏ, checkout thành công → trả về `Order` với status `Pending`
- [ ] Checkout với sản phẩm hết hàng → trả về lỗi `"Insufficient stock"` rõ ràng
- [ ] `GET /api/order` trả về đúng danh sách đơn hàng của customer hiện tại (không thấy đơn của người khác)
- [ ] Cancel đơn ở trạng thái `Pending` → status chuyển `Cancelled`, event `OrderCancelled` được publish
- [ ] `OrderPlaced` event xuất hiện trong RabbitMQ queue sau khi checkout thành công
- [ ] Staff tạo đơn instore thành công với `Type = InStore`

---

### Task 6 — Inventory Service

**Mô tả:** Quản lý tồn kho theo từng cửa hàng, xử lý nhập hàng và bổ sung tồn kho.

**Domain Entities:**
```
StoreInventory
  - Id, StoreId, ProductVariantId (SKU), Quantity, ReservedQuantity
  - AvailableQuantity (computed: Quantity - ReservedQuantity)
  - LowStockThreshold, LastUpdated

InventoryTransaction
  - Id, StoreId, ProductVariantId, Type (Inbound/Outbound/Adjustment/Reserved/Released)
  - Quantity, ReferenceId (OrderId/ShipmentId), PerformedBy, TransactionDate, Note

ReplenishmentRequest
  - Id, StoreId, RequestedBy, ApprovedBy, Status
  - Status: Draft | Submitted | UnderReview | Approved | Shipped | Received | Rejected
  - CreatedAt, UpdatedAt
  - Items: ReplenishmentRequestItem[]

ReplenishmentRequestItem
  - Id, RequestId, ProductVariantId, RequestedQuantity, ApprovedQuantity

InboundShipment
  - Id, ReplenishmentRequestId, StoreId, ShipmentCode
  - Status: Scheduled | InTransit | Arrived | Verified | Discrepancy-Reported
  - ExpectedDate, ReceivedDate
  - Items: InboundShipmentItem[]

InboundShipmentItem
  - Id, ShipmentId, ProductVariantId, ExpectedQuantity, ReceivedQuantity, Condition (Good/Damaged)

InventoryReport (Cycle Count)
  - Id, StoreId, PerformedBy, Status (Draft | Submitted | Approved | Rejected)
  - CountDate, SubmittedAt, ApprovedBy
  - Items: InventoryReportItem[]

InventoryReportItem
  - Id, ReportId, ProductVariantId, SystemQuantity, CountedQuantity
  - Discrepancy (computed), DiscrepancyNote
```

**Công việc cụ thể:**
- [ ] Tạo solution structure: `Inventory.Domain`, `Inventory.Application`, `Inventory.Infrastructure`, `Inventory.API`
- [ ] **Stock APIs:**
  - `GET /api/inventory/store/{storeId}` — xem toàn bộ tồn kho của một store
  - `GET /api/inventory/store/{storeId}/variant/{variantId}` — stock của 1 SKU
  - `PUT /api/inventory/store/{storeId}/variant/{variantId}` — Staff cập nhật thủ công (**UC: Update Stock Levels**)
  - `GET /api/inventory/check?variantId={}&quantity={}` — endpoint public cho Order Service check stock
- [ ] **Replenishment APIs:**
  - `POST /api/inventory/replenishment` — Inventory Staff tạo yêu cầu (**UC: Create Inventory Supply Request**)
  - `GET /api/inventory/replenishment` — danh sách request của store
  - `PUT /api/inventory/replenishment/{id}/submit` — nộp request cho Manager
  - `PUT /api/inventory/replenishment/{id}/approve` — Manager/HQ duyệt (**UC: Approve Inventory Reports**)
  - `PUT /api/inventory/replenishment/{id}/reject` — từ chối request
  - `POST /api/inventory/replenishment/{id}/order` — HQ Supply Chain Manager submit order cho supplier (**UC: Submit Replenishment Order**)
- [ ] **Inbound Shipment APIs:**
  - `GET /api/inventory/shipment` — danh sách inbound shipments của store
  - `PUT /api/inventory/shipment/{id}/receive` — ghi nhận nhận hàng từng item (**UC: Receive Inbound Shipment**)
  - `POST /api/inventory/shipment/{id}/verify` — xác nhận chất lượng (**UC: Verify Shipment Quality**)
  - `POST /api/inventory/shipment/{id}/discrepancy` — báo cáo sai lệch (**UC: Report Stock Discrepancy**)
- [ ] **Cycle Count APIs:**
  - `POST /api/inventory/cycle-count` — Inventory Staff tạo báo cáo kiểm kê (**UC: Perform Cycle Count**)
  - `PUT /api/inventory/cycle-count/{id}/submit` — gửi cho Manager
  - `PUT /api/inventory/cycle-count/{id}/approve` — Manager duyệt (**UC: Approve Inventory Reports**)
- [ ] **Event Consuming** (RabbitMQ):
  - Subscribe `OrderPlaced` → trừ tồn kho (reserve stock), tạo `InventoryTransaction` Outbound
  - Subscribe `OrderCancelled` → hoàn tồn kho, tạo `InventoryTransaction` Released
- [ ] **Event Publishing:**
  - Publish `StockLow` khi `AvailableQuantity < LowStockThreshold` → Notification Service
  - Publish `ReplenishmentApproved` → Notification Service gửi email cho Store Manager
- [ ] Thêm `Inventory.API` vào docker-compose và YARP gateway

**Acceptance Criteria:**
- [ ] Sau khi Order được đặt, `AvailableQuantity` của variant tương ứng giảm đúng số lượng
- [ ] Sau khi Order bị huỷ, `AvailableQuantity` được hoàn lại
- [ ] Inventory Staff tạo Replenishment Request → Manager duyệt → HQ Submit Order flow hoạt động end-to-end
- [ ] Receive Inbound Shipment cập nhật `Quantity` trong `StoreInventory` đúng
- [ ] Cycle Count submit với discrepancy → báo cáo ghi nhận `SystemQuantity` vs `CountedQuantity`
- [ ] `GET /api/inventory/check` trả về `{ "available": true/false, "quantity": N }` đúng

---

## PHASE 3 — Financial & Customer Engagement
> Mục tiêu: Customer có thể thanh toán, nhận điểm thưởng, và request hoàn tiền.

---

### Task 7 — Payment Service

**Mô tả:** Xử lý thanh toán online và offline (POS), hoàn tiền.

**Domain Entities:**
```
Payment
  - Id, OrderId, CustomerId, Amount, Currency
  - Method (Cash | BankTransfer | CreditCard | MoMo | ZaloPay | VNPay)
  - Channel (Online | InStore)
  - Status (Pending | Completed | Failed | Refunded | PartialRefunded)
  - GatewayTransactionId, GatewayResponse (JSON), ProcessedAt

Refund
  - Id, PaymentId, OrderId, RequestedBy
  - Amount, Reason, Status (Pending | Approved | Processed | Rejected)
  - RequestedAt, ProcessedAt, ProcessedBy
```

**Công việc cụ thể:**
- [ ] Tạo solution structure: `Payment.Domain`, `Payment.Application`, `Payment.Infrastructure`, `Payment.API`
- [ ] **Online Payment APIs:**
  - `POST /api/payment/online/initiate` — khởi tạo thanh toán, gọi Payment Gateway (tích hợp VNPay hoặc dùng mock gateway cho dev) (**UC: Select Payment Method**)
  - `POST /api/payment/online/callback` — nhận callback từ Payment Gateway, cập nhật `Payment.Status`
  - `GET /api/payment/history` — Customer xem lịch sử thanh toán (**UC-C13 View Payment History**)
- [ ] **Offline Payment APIs (POS):**
  - `POST /api/payment/offline` — Staff ghi nhận thanh toán tiền mặt/chuyển khoản tại quầy (**UC: Process Offline Payment**)
- [ ] **Refund APIs:**
  - `POST /api/payment/refund` — Customer/Staff tạo yêu cầu hoàn tiền (**UC: Approve Product Refund**)
  - `PUT /api/payment/refund/{id}/approve` — Manager duyệt hoàn tiền
  - `PUT /api/payment/refund/{id}/process` — Thực hiện hoàn tiền qua gateway
- [ ] **Event Consuming:**
  - Subscribe `OrderPlaced` → tạo `Payment` record với status `Pending`
- [ ] **Event Publishing:**
  - Publish `PaymentCompleted` → Order Service cập nhật status → Notification Service → Loyalty Service
  - Publish `RefundProcessed` → Order Service, Inventory Service (hoàn stock nếu cần), Notification Service
- [ ] Tạo **Mock Payment Gateway** (class stub trả về success) để dev không cần tài khoản VNPay thật
- [ ] Thêm `Payment.API` vào docker-compose và YARP gateway

**Acceptance Criteria:**
- [ ] `POST /api/payment/online/initiate` với `OrderId` hợp lệ → trả về payment URL (hoặc mock success redirect)
- [ ] Sau payment callback success → `Payment.Status = Completed`, Order status chuyển `Confirmed`
- [ ] `POST /api/payment/offline` với đủ thông tin → `Payment.Status = Completed` ngay lập tức
- [ ] `GET /api/payment/history` chỉ trả về thanh toán của customer hiện tại
- [ ] Refund flow: Customer request → Manager approve → Payment processed → event published
- [ ] `PaymentCompleted` event xuất hiện trong RabbitMQ sau thanh toán thành công

---

### Task 8 — Loyalty & Promotion Service

**Mô tả:** Quản lý điểm tích luỹ, hạng thành viên và chương trình khuyến mãi.

**Domain Entities:**
```
LoyaltyAccount
  - Id, CustomerId, TotalPoints, AvailablePoints, TierLevel (Bronze/Silver/Gold/Platinum)
  - TierUpdatedAt, CreatedAt

LoyaltyTransaction
  - Id, AccountId, OrderId, Type (Earned | Redeemed | Expired | Adjusted)
  - Points, Description, TransactionDate

MembershipTier
  - Id, Name (Bronze/Silver/Gold/Platinum), MinPoints, MaxPoints
  - DiscountPercentage, FreeShipping, PrioritySupport, Description

PromotionPolicy (Managed by HQ Product Manager)
  - Id, Name, Type (SeasonalMarkdown | MemberDiscount | LoyaltyDiscount | VoucherCode)
  - DiscountType (Percentage | FixedAmount), DiscountValue
  - MinOrderAmount, ApplicableCategories (JSON), ApplicableProducts (JSON)
  - StartDate, EndDate, IsActive, CreatedBy

Voucher
  - Id, Code, PromotionPolicyId, MaxUses, UsedCount, ExpiresAt
```

**Công việc cụ thể:**
- [ ] Tạo solution structure: `Loyalty.Domain`, `Loyalty.Application`, `Loyalty.Infrastructure`, `Loyalty.API`
- [ ] **Loyalty APIs:**
  - `GET /api/loyalty/account` — Customer xem điểm và hạng thành viên (**UC: View Loyalty Points**)
  - `GET /api/loyalty/tier` — Xem tất cả hạng và đặc quyền (**UC: View Membership Tier Status**)
  - `GET /api/loyalty/history` — Lịch sử giao dịch điểm
- [ ] **Promotion APIs:**
  - `POST /api/promotion` — HQ Product Manager tạo chương trình giảm giá (**UC: Apply Seasonal Markdowns**)
  - `GET /api/promotion/active` — Lấy tất cả promo đang hoạt động
  - `POST /api/promotion/validate` — Validate voucher code hoặc kiểm tra discount áp dụng được cho giỏ hàng (**UC: Apply Loyalty Discount**, **UC: Apply Member Discount**)
  - `POST /api/promotion/apply` — Order Service gọi để tính final price sau discount
- [ ] **Event Consuming:**
  - Subscribe `OrderDelivered` / `PaymentCompleted` → tính điểm theo tier rule và credit vào `LoyaltyAccount`
  - Subscribe `OrderCancelled` → reverse điểm nếu đã cộng
- [ ] Tạo rule engine cơ bản: points = `(OrderAmount * tierMultiplier)`, tự động upgrade tier khi đủ điểm
- [ ] Thêm `Loyalty.API` vào docker-compose và YARP gateway

**Acceptance Criteria:**
- [ ] Sau `PaymentCompleted`, `LoyaltyAccount.AvailablePoints` tăng đúng theo rule
- [ ] `GET /api/loyalty/account` hiển thị đúng điểm, tier hiện tại, và progress đến tier tiếp theo
- [ ] Tạo promo `SeasonalMarkdown` 20% cho category "Shoe" → `POST /api/promotion/validate` với cart có Shoe → trả về discount đúng 20%
- [ ] Khách hàng đạt đủ điểm → tier tự động upgrade, `LoyaltyTransaction` ghi lại
- [ ] Voucher code hết hạn → validate trả về lỗi rõ ràng

---

### Task 9 — Notification Service

**Mô tả:** Service trung tâm gửi email/SMS cho tất cả các sự kiện quan trọng.

**Domain Entities:**
```
NotificationLog
  - Id, RecipientEmail, RecipientPhone, Channel (Email | SMS)
  - TemplateType, Subject, Body, Status (Sent | Failed | Queued), SentAt, Error
```

**Công việc cụ thể:**
- [ ] Tạo solution: `Notification.Domain`, `Notification.Application`, `Notification.Infrastructure`, `Notification.API`
- [ ] Tạo các email templates:
  - `OrderConfirmation` — sau đặt hàng thành công
  - `OrderStatusUpdate` — khi đơn chuyển trạng thái (Shipped, Delivered...)
  - `PaymentConfirmation` — sau thanh toán thành công
  - `RefundProcessed` — sau hoàn tiền
  - `LowStockAlert` — gửi Inventory Staff/Manager khi tồn kho thấp
  - `ReplenishmentApproved` — gửi Store Manager khi HQ duyệt bổ sung hàng
  - `PasswordReset` — (bổ sung vào IAM OTP flow nếu cần template riêng)
- [ ] **Event Consuming** (tất cả từ RabbitMQ):
  - Subscribe `OrderPlaced` → gửi `OrderConfirmation` email cho customer
  - Subscribe `OrderStatusChanged` → gửi `OrderStatusUpdate`
  - Subscribe `PaymentCompleted` → gửi `PaymentConfirmation`
  - Subscribe `RefundProcessed` → gửi `RefundProcessed`
  - Subscribe `StockLow` → gửi `LowStockAlert` cho Inventory Staff + Manager
  - Subscribe `ReplenishmentApproved` → gửi email cho Store Manager
- [ ] Tích hợp SMTP (dùng MailHog trong Docker cho dev, cấu hình SMTP thật qua env vars)
- [ ] `GET /api/notification/logs` — Admin xem lịch sử thông báo đã gửi
- [ ] Retry policy: nếu gửi email fail → retry 3 lần với exponential backoff

**Acceptance Criteria:**
- [ ] MailHog UI (`http://localhost:8025`) nhận được email sau khi đặt hàng thành công
- [ ] MailHog nhận email `LowStockAlert` khi tồn kho của một variant xuống dưới threshold
- [ ] Notification log có record với `Status = Sent` sau mỗi email thành công
- [ ] Email fail → retry đúng 3 lần → log `Status = Failed` với error message

---

## PHASE 4 — Intelligence & Analytics
> Mục tiêu: Manager và HQ có dashboard và báo cáo để ra quyết định kinh doanh.

---

### Task 10 — Reporting & Analytics Service

**Mô tả:** Tổng hợp dữ liệu từ các service để tạo báo cáo kinh doanh.

**Domain Entities:**
```
SalesSnapshot (denormalized read model — cập nhật qua events)
  - Id, StoreId, Date, TotalOrders, TotalRevenue, TotalItemsSold
  - TopProductId, TopCategoryId

ReportExport
  - Id, ReportType, RequestedBy, Parameters (JSON), GeneratedAt, FilePath, Status
```

**Công việc cụ thể:**
- [ ] Tạo solution: `Reporting.Domain`, `Reporting.Application`, `Reporting.Infrastructure`, `Reporting.API`
- [ ] **Dashboard APIs:**
  - `GET /api/reporting/revenue?storeId={}&from={}&to={}` — Doanh thu theo kỳ (**UC: Monitor Store Revenue**)
  - `GET /api/reporting/orders/summary` — Tổng quan đơn hàng (tổng số, theo status, theo ngày)
  - `GET /api/reporting/products/top-selling` — Sản phẩm bán chạy nhất
  - `GET /api/reporting/inventory/summary` — Tổng quan tồn kho (items low stock, items out of stock)
- [ ] **Report Generation APIs:**
  - `POST /api/reporting/generate` — Manager tạo báo cáo (type: Sales/Inventory/Staff, date range) (**UC: Generate Sales Report**)
  - `GET /api/reporting/exports/{id}/download` — Download file báo cáo (CSV hoặc PDF)
- [ ] **HQ Sync API:**
  - `GET /api/reporting/hq/summary` — HQ xem tổng hợp toàn hệ thống franchise (**UC: Send Statistics to HQ**)
- [ ] **Event Consuming:**
  - Subscribe `OrderDelivered` + `PaymentCompleted` → cập nhật `SalesSnapshot`
  - Subscribe `ReplenishmentApproved` → ghi nhận vào inventory report read model
- [ ] Thêm `Reporting.API` vào docker-compose và YARP gateway

**Acceptance Criteria:**
- [ ] `GET /api/reporting/revenue?storeId=X&from=2025-01-01&to=2025-12-31` trả về tổng doanh thu đúng với đơn hàng đã placed trong kỳ
- [ ] `GET /api/reporting/products/top-selling` trả về top 10 sản phẩm có `totalItemsSold` cao nhất
- [ ] `POST /api/reporting/generate` với type `Sales` → tạo file CSV download được
- [ ] Dashboard data cập nhật trong vòng vài giây sau khi có `PaymentCompleted` event (eventual consistency)

---

## PHASE 5 — API Gateway Production Ready
> Mục tiêu: Gateway bảo vệ toàn bộ hệ thống, route đến tất cả services.

---

### Task 11 — API Gateway Hardening

**Mô tả:** Cập nhật YARP gateway để sẵn sàng cho production.

**Công việc cụ thể:**
- [ ] Thêm routes cho tất cả services mới: `order`, `inventory`, `payment`, `loyalty`, `notification`, `reporting`
- [ ] Cấu hình **Rate Limiting**: `AspNetCoreRateLimit` hoặc built-in .NET 7+ rate limiter
  - Global: 100 req/phút mỗi IP
  - Auth endpoints: 10 req/phút (chống brute force)
  - Payment endpoints: 20 req/phút
- [ ] Cấu hình **Authorization Policies** trên từng route group:
  - `api/admin/*` → chỉ role `HQ_System_Admin`
  - `api/reporting/*` → role `Store_Manager` hoặc `HQ_Supply_Chain_Manager`
  - `api/inventory/*` → role `Inventory_Staff`, `Store_Manager`, `HQ_Supply_Chain_Manager`
  - `api/order/*` → authenticated users
  - `api/product/*` (GET) → anonymous; (POST/PUT/DELETE) → `HQ_Product_Manager`
- [ ] Thêm **Correlation ID middleware**: inject `X-Correlation-Id` header vào mỗi request để trace qua các services
- [ ] Thêm **Request logging middleware**: log method, path, status code, duration
- [ ] Thêm **Global Exception Handler** trong tất cả services → trả về JSON chuẩn: `{ "error": { "code": "...", "message": "..." } }`
- [ ] Tất cả service URLs đọc từ environment variables, không hardcode

**Acceptance Criteria:**
- [ ] Gọi `api/admin/users` không có token → 401; có token role Customer → 403
- [ ] Gọi quá 10 lần login trong 1 phút → 429 Too Many Requests
- [ ] Mỗi request log có `correlationId` nhất quán giữa gateway và downstream service
- [ ] `appsettings.json` của gateway không còn `localhost` — tất cả đọc từ env vars

---

## PHASE 6 — React Frontend SPA
> Mục tiêu: Mọi actor trong Use Case Diagram đều thực hiện được nghiệp vụ qua UI.

---

### Task 12 — Customer Portal (React SPA)

**Mô tả:** Giao diện dành cho Customer truy cập qua trình duyệt.

**Công việc cụ thể:**
- [ ] Setup project: `Vite + React + TypeScript + TailwindCSS`
- [ ] Setup `axios` instance với auto-attach Bearer token + refresh token interceptor
- [ ] Trang **Auth:**
  - Register → OTP verify email → login (**UC: Register New Account**, **UC: Validate Credentials**)
  - Forgot password → OTP reset (**UC: Recover Forgotten Password**)
- [ ] Trang **Product Catalog:**
  - Filter sidebar (category tree, gender, price range, technology) (**UC: View Product Catalog**)
  - Search bar với debounce (**UC-C09 Search Product**)
  - Product card grid với badge "Limited Stock" / "Out of Stock"
- [ ] Trang **Product Detail:**
  - Gallery ảnh, chọn color/size variant (**UC-C03 View Product Detail**, **UC: Select Size & Color**)
  - Hiển thị promo/discount badge nếu có
  - Button "Add to Cart" (**UC-C04 Add Product to Cart**)
- [ ] **Cart Sidebar / Page:**
  - Danh sách items, cập nhật quantity, xóa, save-for-later (**UC: Update Item Quantity**, **UC: Remove Item from Cart**, **UC: Save for Later**)
  - Ô nhập voucher code (**UC: Apply Loyalty Discount**)
  - Hiển thị tổng tiền sau discount
- [ ] Trang **Checkout:**
  - Chọn địa chỉ giao hàng / thêm mới
  - Chọn phương thức thanh toán (**UC: Select Payment Method**)
  - Confirm order → redirect đến payment (**UC: Place Order Online**)
- [ ] Trang **Order History:**
  - Danh sách đơn hàng (**UC-C12 View Order History**)
  - Chi tiết đơn + timeline status (**UC: Track Order & Delivery**)
  - Button "Request Return/Refund" (**UC-C15 Request Return/Refund**)
- [ ] Trang **Profile:**
  - Upload avatar (Cloudinary), cập nhật thông tin (**UC: Update Profile**)
  - Quản lý địa chỉ
- [ ] Trang **Loyalty & Payment History:**
  - Điểm tích luỹ, tier, lịch sử giao dịch điểm (**UC: View Loyalty Points**, **UC: View Membership Tier Status**)
  - Lịch sử thanh toán (**UC-C13 View Payment History**)
- [ ] Thêm `customer-app` container vào docker-compose (Nginx serve static build)

**Acceptance Criteria:**
- [ ] Customer đăng ký → verify OTP → login thành công → về trang catalog
- [ ] Tìm kiếm "Air Max" → thấy sản phẩm đúng, filter theo gender "Men" thu hẹp kết quả
- [ ] Thêm sản phẩm vào giỏ → checkout → nhập địa chỉ → chọn thanh toán → đặt hàng thành công → nhận email xác nhận (MailHog)
- [ ] `View Order History` hiển thị đơn vừa đặt với status `Pending`
- [ ] `Request Return/Refund` với đơn `Delivered` → tạo request thành công
- [ ] Upload avatar → ảnh mới hiển thị ngay lập tức

---

### Task 13 — Staff & Manager Portal (React SPA)

**Mô tả:** Giao diện cho Sale Staff, Inventory Staff, và Store Manager.

**Công việc cụ thể:**
- [ ] Trang **POS (Sale Staff):**
  - Tìm kiếm sản phẩm, chọn variant → tạo đơn instore (**UC: Process In-Store Purchase**)
  - Nhập thông tin khách (phone/email lookup), apply member discount
  - Chọn phương thức thanh toán offline → confirm → in receipt (**UC: Process Offline Payment**)
- [ ] Trang **Customer Service (Sale Staff):**
  - Tìm kiếm đơn hàng của khách theo OrderCode hoặc email
  - Xem chi tiết, cập nhật status, tạo return/refund request (**UC: Approve Product Refund**)
- [ ] Trang **Inventory Management (Inventory Staff):**
  - Xem bảng tồn kho của store (**UC: Verify Current Inventory**)
  - Update stock levels (**UC: Update Stock Levels**)
  - Tạo Replenishment Request (**UC: Create Inventory Supply Request**, **UC: Submit Replenishment Order**)
  - Receive Inbound Shipment form (**UC: Receive Inbound Shipment**, **UC: Verify Shipment Quality**)
  - Tạo báo cáo kiểm kê Cycle Count (**UC: Perform Cycle Count**, **UC: Report Stock Discrepancy**)
- [ ] Trang **Manager Dashboard:**
  - Revenue chart (daily/monthly/yearly) (**UC: Monitor Store Revenue**)
  - Top-selling products, low-stock alerts
  - Phê duyệt Replenishment Requests (**UC: Approve Inventory Reports**, **UC: Manage Stock Replenishment**)
  - Phê duyệt Refund requests
  - Export báo cáo CSV (**UC: Generate Sales Report**)
- [ ] Thêm `staff-app` container vào docker-compose

**Acceptance Criteria:**
- [ ] Sale Staff tạo đơn instore cho khách → payment offline → đơn có status `Completed`
- [ ] Inventory Staff tạo Replenishment Request → Manager thấy request trong dashboard → duyệt → Inventory Staff nhận thông báo (email)
- [ ] Manager xem Revenue chart hiển thị đúng doanh thu của các đơn hàng đã hoàn thành
- [ ] Manager export báo cáo Sales tháng hiện tại → file CSV download được và có đúng dữ liệu

---

### Task 14 — Admin Portal (React SPA)

**Mô tả:** Giao diện cho HQ System Admin và HQ Product Manager.

**Công việc cụ thể:**
- [ ] Trang **User Management (HQ System Admin):**
  - Danh sách users với filter theo role, status (**UC: Manage System User Accounts**)
  - Tạo/khoá/mở khoá account, reset password
  - Gán Role cho user (**UC: Assign Access Permissions**)
- [ ] Trang **Product Management (HQ Product Manager):**
  - CRUD product, category, variant, images (**UC: Sync Product Catalog**)
  - Kích hoạt/vô hiệu hoá sản phẩm
  - Tạo/cập nhật chương trình Promotion, Seasonal Markdown (**UC: Apply Seasonal Markdowns**, **UC: Establish Global Pricing Policy**)
- [ ] Trang **Franchise Policy:**
  - Cập nhật Security Policy (lockout, password rules) (**UC: Define Franchise Operation Policies**)
- [ ] Trang **HQ Supply Chain (HQ Supply Chain Manager):**
  - Xem tất cả Replenishment Requests toàn hệ thống (**UC: Process Replenishment Request**)
  - Verify global stock availability trước khi approve (**UC: Verify Global Stock Availability**)
  - Approve/Reject requests (**UC: Validate Franchise Credit**)
- [ ] Trang **Audit Logs (HQ System Admin):**
  - Xem lịch sử hoạt động hệ thống (từ Notification logs, IAM audit)
- [ ] Thêm `admin-app` container vào docker-compose

**Acceptance Criteria:**
- [ ] HQ Admin tạo account Inventory Staff → gán role `Inventory_Staff` → user login với account mới thành công
- [ ] HQ Product Manager tạo promo "Summer Sale 15%" cho category "Shoe", StartDate/EndDate hợp lệ → promo xuất hiện trên sản phẩm trong Customer Portal
- [ ] HQ Supply Chain Manager xem tất cả pending replenishment requests, approve 1 request → Store Manager nhận email
- [ ] Admin vô hiệu hoá 1 product → product không còn xuất hiện trong Customer Portal catalog

---

## PHASE 7 — DevOps & Quality Assurance
> Mục tiêu: Hệ thống tự động build, test, deploy và đáp ứng các yêu cầu phi chức năng của SRS.

---

### Task 15 — CI/CD Pipeline (GitLab CI)

**Mô tả:** Tự động hoá build, test và deploy khi push code lên GitLab.

**Công việc cụ thể:**
- [ ] Tạo `.gitlab-ci.yml` với các stages:
  - `build` — `dotnet build` tất cả services, fail fast nếu compile error
  - `test` — `dotnet test` chạy tất cả unit tests
  - `docker-build` — build Docker images cho tất cả services
  - `docker-push` — push images lên GitLab Container Registry (chỉ chạy khi merge vào `main`/`dev`)
  - `deploy` — `docker compose pull && docker compose up -d` trên server (nếu có server deploy)
- [ ] Tạo thư mục `Tests/` với các project test:
  - `IAM.UnitTests` — test AuthService, TokenService, PermissionService
  - `Product.UnitTests` — test ProductService, CategoryService
  - `Order.UnitTests` — test cart logic, order status machine
  - `Inventory.UnitTests` — test replenishment flow, stock calculation
- [ ] Minimum test coverage: 70% cho Application layer của mỗi service
- [ ] Cache `nuget` packages giữa các CI runs để tăng tốc
- [ ] Tạo `README.md` ở root với hướng dẫn: prerequisites, setup local, `docker compose up`, link API docs (Swagger)

**Acceptance Criteria:**
- [ ] Push code lên nhánh `dev` → GitLab pipeline trigger, build & test pass tự động
- [ ] Merge vào `main` → images được build và push lên GitLab Container Registry
- [ ] `dotnet test` pass ≥ 70% coverage trên Application layer
- [ ] Pipeline thất bại nếu có compile error — không cho merge code lỗi
- [ ] `README.md` có đầy đủ hướng dẫn để một người mới clone repo và `docker compose up` trong 10 phút

---

### Task 16 — End-to-End Testing & Performance Validation

**Mô tả:** Kiểm tra toàn bộ hệ thống theo các yêu cầu trong SRS.

**Công việc cụ thể:**
- [ ] Viết E2E test scenarios cho 5 happy path quan trọng nhất:
  1. **Customer Purchase Flow:** Register → Search Product → Add to Cart → Checkout → Payment → Receive email
  2. **In-Store POS Flow:** Staff login → Create order → Process offline payment → Order completed
  3. **Inventory Replenishment Flow:** Staff tạo request → Manager approve → HQ confirm → Receive shipment → Stock updated
  4. **Return & Refund Flow:** Customer request → Staff verify → Manager approve → Payment refunded → Email sent
  5. **Loyalty Points Flow:** Customer places order → Payment completed → Points awarded → Tier upgraded
- [ ] **Performance test** (theo SRS PER-1, PER-2, PER-3):
  - Dùng `k6` hoặc Azure Load Testing: simulate 150 concurrent users
  - `GET /api/product` phải load trong ≤ 4 giây (**PER-2**)
  - `POST /api/order/checkout` phải phản hồi ≤ 6 giây (**PER-3**)
  - IAM `/api/auth/login` phải phản hồi < 500ms (**PER-4**)
- [ ] **Security Checklist:**
  - [ ] SQL Injection test trên tất cả input endpoints
  - [ ] JWT tamper test — thay đổi payload mà không có private key → 401
  - [ ] Verify customer A không truy cập được order của customer B
  - [ ] Verify `api/admin/*` endpoint từ chối token không có admin role
- [ ] Fix tất cả issues phát hiện từ E2E và performance test

**Acceptance Criteria:**
- [ ] Cả 5 happy path E2E scenarios pass hoàn toàn từ đầu đến cuối
- [ ] `k6` report: 150 concurrent users, P95 response time ≤ 4 giây cho catalog, ≤ 6 giây cho checkout
- [ ] Tất cả security test cases pass (không có injection, không có data leakage, không có auth bypass)
- [ ] Zero critical bugs còn tồn tại sau phase này

---

## Tổng kết — Checklist Final Delivery

Khi tất cả 16 task trên hoàn thành, dự án sẽ có:

### ✅ Infrastructure
- [ ] `docker compose up` chạy toàn bộ hệ thống (9 services + 3 DB + RabbitMQ + MailHog + 3 Frontend)
- [ ] Tất cả services healthy, gateway accessible tại `http://localhost:5000`
- [ ] GitLab CI/CD tự động build và test mỗi khi push code

### ✅ Backend Services (8 microservices)
- [ ] **IAM Service** — Auth, Role, Permission, Security Policy, Password Reset
- [ ] **UserProfile Service** — Profile, Avatar (Cloudinary), Address, Preferences
- [ ] **Product Service** — Catalog, Category, Variant, Image, Search, Filter, Status
- [ ] **Order Service** — Cart, Checkout, In-Store POS, Order Status, Cancellation, Tracking
- [ ] **Inventory Service** — Stock, Replenishment, Inbound Shipment, Cycle Count
- [ ] **Payment Service** — Online, Offline, Refund, History
- [ ] **Loyalty Service** — Points, Tiers, Promotions, Vouchers, Seasonal Markdowns
- [ ] **Reporting Service** — Revenue, Sales Report, HQ Dashboard, CSV Export
- [ ] **Notification Service** — Email templates cho tất cả events quan trọng

### ✅ Frontend (3 portals)
- [ ] **Customer Portal** — Browse, Search, Cart, Checkout, Order History, Profile, Loyalty
- [ ] **Staff & Manager Portal** — POS, Inventory, CSKH, Dashboard, Reports
- [ ] **Admin Portal** — User Management, Product Management, Franchise Policy, HQ Supply Chain

### ✅ Quality
- [ ] ≥ 70% unit test coverage trên Application layer
- [ ] 5 E2E scenarios pass end-to-end
- [ ] Performance: 150 concurrent users, P95 ≤ 4s (catalog), ≤ 6s (checkout)
- [ ] Security: không có auth bypass, không có data leakage

---

## Thứ tự ưu tiên thực hiện (Dependencies)

```
Task 1 (Fix IAM)
Task 2 (Fix Product)        ──┐
Task 3 (Fix UserProfile)      ├──► Task 4 (Docker) ──► Task 11 (Gateway)
                              │
Task 4 (Docker) ─────────────┘
                              │
                              ├──► Task 5 (Order) ──┐
                              │                     ├──► Task 7 (Payment) ──► Task 8 (Loyalty)
                              ├──► Task 6 (Inventory)┘
                              │
                              └──► Task 9 (Notification) ─────────────────────────────────┐
                                                                                           │
Task 8 (Loyalty) ──► Task 10 (Reporting) ──► Task 12 (Customer UI) ──► Task 13 (Staff UI) ┤
                                         ──► Task 14 (Admin UI) ──────────────────────────┘
                                                                                           │
                                          Task 15 (CI-CD) ◄── Task 16 (E2E) ◄─────────────┘
```

> **Tip:** Task 1 → 4 là nền tảng bắt buộc. Task 5 + 6 là core (làm song song được).
> Task 7 + 8 + 9 + 10 có thể làm song song sau khi 5 + 6 xong.
> Frontend (12, 13, 14) có thể bắt đầu xây UI shell từ Phase 2, connect API dần dần.
