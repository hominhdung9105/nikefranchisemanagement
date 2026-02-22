# 📝 Development Checklist - Nike Franchise Management
**Target:** Hoàn thiện project trong 10 tuần

---

## 🔴 PHASE 0: CRITICAL FIXES (Week 1) — **IN PROGRESS**

### ✅ Day 1-2: Fix Product Service
- [ ] **CRITICAL:** Remove `InventoryQuantity` from `ProductVariant` entity
- [ ] Add `IsActive` (bool) field to `Product` entity
- [ ] Add `Status` enum (`Active`, `Discontinued`) to `Product`
- [ ] Update `ProductConfiguration` in Infrastructure
- [ ] Create EF Core migration
- [ ] Update all queries to filter `IsActive = true` by default
- [ ] Add `GET /api/product/search` with filters (q, category, gender, price, technology)
- [ ] Add `GET /api/category/tree` endpoint
- [ ] Add `PATCH /api/product/{id}/status` endpoint
- [ ] Test all Product APIs

### ✅ Day 3: Complete IAM Service
- [ ] Replace magic string `"Active"` with `UserStatus` enum
- [ ] Create `UserStatusExtensions` for EF mapping
- [ ] Implement `POST /api/auth/forgot-password` (send OTP via email)
- [ ] Implement `POST /api/auth/reset-password` (reset with OTP)
- [ ] Create `ISecurityPolicyService` + `SecurityPolicyService`
- [ ] Add `GET /api/security-policy` endpoint
- [ ] Add `PUT /api/security-policy` endpoint
- [ ] Apply `SecurityPolicy` to lockout logic in `LoginAsync`
- [ ] Add `GET /api/user/me` endpoint
- [ ] Test all IAM APIs

### ✅ Day 4: Complete UserProfile Service
- [ ] Add `AvatarUrl` field to `Profile` entity + migration
- [ ] Setup Cloudinary SDK (add NuGet package)
- [ ] Create `ICloudinaryService` + `CloudinaryService`
- [ ] Add `POST /api/userProfile/{userId}/avatar` endpoint
- [ ] Add `DELETE /api/userProfile/{userId}/avatar` endpoint
- [ ] Create `StoreController` stub
- [ ] Add `GET /api/store` endpoint (return mock data for now)
- [ ] Add `GET /api/store/{id}` endpoint
- [ ] Test all UserProfile APIs

### ✅ Day 5: Quick Wins & Cleanup
- [ ] Add `app.MapHealthChecks("/health")` to all 10 services
- [ ] Remove all `WeatherForecastController.cs` files
- [ ] Standardize API response format (create `ApiResponse<T>` wrapper)
- [ ] Create `.env.example` with all required env vars
- [ ] Create `README.md` with setup instructions
- [ ] Test health checks: `GET http://localhost:5000/health` for each service

---

## 🟡 PHASE 1: INFRASTRUCTURE (Week 2)

### Day 1-2: Docker Setup — Part 1
- [ ] Create `Dockerfile` for IAM.API (multi-stage build)
- [ ] Create `Dockerfile` for Product.API
- [ ] Create `Dockerfile` for UserProfile.API
- [ ] Create `Dockerfile` for Order.API
- [ ] Create `Dockerfile` for Inventory.API
- [ ] Create `Dockerfile` for Payment.API
- [ ] Create `Dockerfile` for Loyalty.API
- [ ] Create `Dockerfile` for Reporting.API
- [ ] Create `Dockerfile` for SupplyRequest.API
- [ ] Create `Dockerfile` for Policy.API
- [ ] Create `Dockerfile` for YarpApiGateway

### Day 3-4: Docker Setup — Part 2
- [ ] Create `docker-compose.yml` at root
- [ ] Add `iam-db` service (SQL Server)
- [ ] Add `product-db` service
- [ ] Add `userprofile-db` service
- [ ] Add `order-db` service
- [ ] Add `inventory-db` service
- [ ] Add `payment-db` service
- [ ] Add `loyalty-db` service
- [ ] Add `reporting-db` service
- [ ] Add `supplyrequest-db` service
- [ ] Add `policy-db` service
- [ ] Add `rabbitmq` service (with management UI)
- [ ] Add `mailhog` service (SMTP mock)
- [ ] Add all API services with `depends_on` + health checks
- [ ] Add `api-gateway` service
- [ ] Create `docker-compose.override.yml` for dev (port mappings, volumes)

### Day 5: Docker Configuration & Testing
- [ ] Update all `appsettings.json` to read from env vars
- [ ] Configure connection strings: `${DB_CONNECTION}`
- [ ] Configure RabbitMQ: `${RABBITMQ_HOST}`, `${RABBITMQ_PORT}`
- [ ] Configure JWT: `${JWT_PRIVATE_KEY}`, `${JWT_PUBLIC_KEY}`
- [ ] Configure Cloudinary: `${CLOUDINARY_URL}`
- [ ] Configure SMTP: `${SMTP_HOST}`, `${SMTP_PORT}`
- [ ] Fix API Gateway routes: replace `localhost` with Docker service names
- [ ] Add EF Core auto-migration on startup (or separate migration container)
- [ ] Create `Makefile` with commands: `make up`, `make down`, `make logs`
- [ ] **TEST:** `docker compose up --build` → all services healthy
- [ ] **TEST:** `GET http://localhost:5000/api/product` (via gateway)

---

## 🟢 PHASE 2: CORE BUSINESS SERVICES (Week 3-4)

### Week 3: Order Service + RabbitMQ

#### Day 1: RabbitMQ Infrastructure
- [ ] Add `RabbitMQ.Client` NuGet to all services
- [ ] Create `Shared` project: `Events`, `RabbitMQ` infrastructure
- [ ] Create event classes: `OrderPlaced`, `OrderCancelled`, `OrderDelivered`
- [ ] Create `IRabbitMqPublisher` + `RabbitMqPublisher`
- [ ] Create `IRabbitMqConsumer` + `RabbitMqConsumer`
- [ ] Test publish/consume với RabbitMQ management UI

#### Day 2-3: Order Service Domain & Application
- [ ] Create `Cart`, `CartItem` entities in Order.Domain
- [ ] Create `ICartService` interface
- [ ] Implement `CartService`: Add, Update, Remove, SaveForLater
- [ ] Create `IOrderService` interface
- [ ] Implement `OrderService`: Checkout, PlaceOrder, Cancel, UpdateStatus
- [ ] Create `IInventoryClient` (HTTP client to call Inventory Service)
- [ ] Add stock validation in Checkout flow

#### Day 4-5: Order Service API
- [ ] Create `CartController`: GET, POST, PUT, DELETE, PATCH
- [ ] Create `OrderController`: POST checkout, GET orders, GET /{id}, POST cancel, GET track
- [ ] Implement RabbitMQ publisher in OrderService
- [ ] Publish `OrderPlaced` after successful checkout
- [ ] Publish `OrderCancelled` after cancel
- [ ] Add Order.API to docker-compose
- [ ] **TEST:** Create cart → add items → checkout → order created

### Week 4: Inventory Service

#### Day 1-2: Inventory Service Domain & Application
- [ ] Create `ReplenishmentRequest`, `ReplenishmentRequestItem` entities
- [ ] Create `InboundShipment`, `InboundShipmentItem` entities
- [ ] Create `InventoryReport`, `InventoryReportItem` entities
- [ ] Create `IInventoryService` interface
- [ ] Implement `InventoryService`: CheckStock, UpdateStock, ReserveStock, ReleaseStock
- [ ] Create `IReplenishmentService` interface
- [ ] Implement `ReplenishmentService`: Create, Submit, Approve, Reject

#### Day 3-4: Inventory Service API & Events
- [ ] Create `StockController`: GET, PUT, check-availability
- [ ] Create `ReplenishmentController`: POST, GET, PUT approve/reject
- [ ] Create `ShipmentController`: GET, PUT receive/verify
- [ ] Create `CycleCountController`: POST, PUT submit/approve
- [ ] Implement RabbitMQ consumer: subscribe `OrderPlaced`
- [ ] Implement logic: OrderPlaced → ReserveStock → create InventoryTransaction
- [ ] Implement RabbitMQ consumer: subscribe `OrderCancelled`
- [ ] Implement logic: OrderCancelled → ReleaseStock
- [ ] Publish `StockLow` event when AvailableQuantity < Threshold
- [ ] Add Inventory.API to docker-compose

#### Day 5: Integration Testing
- [ ] **TEST E2E:** Order checkout → Inventory reserve stock → verify AvailableQuantity decreased
- [ ] **TEST E2E:** Order cancel → Inventory release stock → verify AvailableQuantity restored
- [ ] **TEST:** Replenishment flow: Staff create → Manager approve → HQ submit order

---

## 🟢 PHASE 3: FINANCIAL & ENGAGEMENT (Week 5)

### Day 1-2: Payment Service
- [ ] Create `IPaymentService` interface
- [ ] Implement `PaymentService`: InitiateOnline, ProcessOffline, ProcessRefund
- [ ] Create `MockPaymentGateway` class (simulate VNPay)
- [ ] Create `PaymentController`: POST initiate, POST callback, GET history
- [ ] Create `RefundController`: POST request, PUT approve/process
- [ ] Implement RabbitMQ consumer: subscribe `OrderPlaced` → create Payment (Pending)
- [ ] Implement RabbitMQ publisher: publish `PaymentCompleted` after successful payment
- [ ] Add Payment.API to docker-compose
- [ ] **TEST:** Checkout → Payment initiated → callback → PaymentCompleted event

### Day 3-4: Loyalty Service
- [ ] Create `Promotion`, `Voucher` entities in Loyalty.Domain
- [ ] Create `ILoyaltyService` interface
- [ ] Implement `LoyaltyService`: GetAccount, GetHistory, CalculatePoints, UpgradeTier
- [ ] Create `IPromotionService` interface
- [ ] Implement `PromotionService`: CreatePromo, ValidateVoucher, ApplyDiscount
- [ ] Create `LoyaltyController`: GET account, GET tiers, GET history
- [ ] Create `PromotionController`: POST, GET, POST validate
- [ ] Implement RabbitMQ consumer: subscribe `PaymentCompleted` → credit points
- [ ] Implement points calculation: `OrderAmount * TierMultiplier`
- [ ] Implement auto tier upgrade logic
- [ ] Add Loyalty.API to docker-compose
- [ ] **TEST:** Payment completed → Points awarded → Tier upgraded

### Day 5: Notification Service
- [ ] Create email templates (Handlebars or Razor): OrderConfirmation, PaymentConfirmation, etc.
- [ ] Create `IEmailService` interface
- [ ] Implement `EmailService` with SMTP (MailHog)
- [ ] Create `INotificationService` interface
- [ ] Implement `NotificationService`: SendEmail, LogNotification
- [ ] Implement RabbitMQ consumers:
  - [ ] Subscribe `OrderPlaced` → send OrderConfirmation
  - [ ] Subscribe `PaymentCompleted` → send PaymentConfirmation
  - [ ] Subscribe `StockLow` → send LowStockAlert
  - [ ] Subscribe `ReplenishmentApproved` → send email to Store Manager
- [ ] Add Notification.API to docker-compose
- [ ] Add MailHog to docker-compose (port 8025)
- [ ] **TEST:** Checkout → email received in MailHog UI

---

## 🔵 PHASE 4: ANALYTICS & REMAINING SERVICES (Week 6)

### Day 1-2: Reporting Service
- [ ] Create `SalesSnapshot` entity (read model)
- [ ] Create `ReportExport` entity
- [ ] Create `IReportingService` interface
- [ ] Implement `ReportingService`: GetRevenue, GetOrderSummary, GetTopSelling, GetInventorySummary
- [ ] Create `DashboardController`: GET revenue, orders/summary, products/top-selling, inventory/summary
- [ ] Create `ReportController`: POST generate, GET /{id}/download
- [ ] Implement RabbitMQ consumers: update read models on OrderDelivered, PaymentCompleted
- [ ] Implement CSV export functionality
- [ ] Add Reporting.API to docker-compose
- [ ] **TEST:** Dashboard APIs return correct aggregated data

### Day 3: Policy Service
- [ ] Create `IPolicyService` interface
- [ ] Implement `PolicyService`: CreatePolicy, GetPolicies, UpdatePolicy
- [ ] Create `PolicyController`: GET, POST, PUT, DELETE
- [ ] Add Policy.API to docker-compose (already has entities)
- [ ] **TEST:** CRUD operations on policies

### Day 4-5: SupplyRequest Service (merge with Inventory or standalone)
- [ ] Create `ISupplyRequestService` interface
- [ ] Implement `SupplyRequestService`: Create, Submit, Approve, Reject, Fulfill
- [ ] Create `SupplyRequestController`: POST, GET, PUT
- [ ] Add SupplyRequest.API to docker-compose (already has entities)
- [ ] **TEST:** Create supply request → Approve → Fulfill

---

## 🟣 PHASE 5: FRONTEND (Week 7-9)

### Week 7: Customer Portal (React)

#### Day 1: Setup & Auth
- [ ] Create React project: `npx create vite customer-portal --template react-ts`
- [ ] Setup TailwindCSS
- [ ] Install dependencies: `axios`, `react-router-dom`, `zustand` (state), `react-hook-form`
- [ ] Create `axiosInstance` with auto-attach token + refresh interceptor
- [ ] Create pages: Login, Register, VerifyOTP, ForgotPassword, ResetPassword
- [ ] **TEST:** Register → OTP → Login → JWT stored

#### Day 2: Product Catalog & Search
- [ ] Create `ProductCatalogPage` with filter sidebar
- [ ] Implement category filter (call `/api/category/tree`)
- [ ] Implement gender, price range, technology filters
- [ ] Implement search bar with debounce (call `/api/product/search`)
- [ ] Create `ProductCard` component with image, name, price, badge
- [ ] **TEST:** Search "Air Max" → correct results, filter works

#### Day 3: Product Detail & Cart
- [ ] Create `ProductDetailPage` with image gallery
- [ ] Add variant selector (color, size)
- [ ] Add "Add to Cart" button → call `/api/cart/items`
- [ ] Create `CartSidebar` component
- [ ] Show cart items, quantity controls, remove, save-for-later
- [ ] **TEST:** Add product → cart updated

#### Day 4: Checkout
- [ ] Create `CheckoutPage`
- [ ] Address selection/add new form
- [ ] Payment method selection
- [ ] Voucher code input
- [ ] Order summary
- [ ] "Confirm Order" button → call `/api/order/checkout`
- [ ] **TEST:** Full checkout flow → order created

#### Day 5: Order History & Profile
- [ ] Create `OrderHistoryPage` → call `/api/order`
- [ ] Create `OrderDetailPage` with timeline
- [ ] Add "Request Return" button
- [ ] Create `ProfilePage`: avatar upload, edit info, addresses
- [ ] Create `LoyaltyPage`: points, tier, history
- [ ] Add `customer-portal` to docker-compose (Nginx serve build)
- [ ] **TEST:** All pages functional

### Week 8: Staff & Manager Portal

#### Day 1-2: POS (Sale Staff)
- [ ] Create React project: `staff-portal`
- [ ] Create `POSPage`: search product, select variant, add to cart
- [ ] Customer lookup (phone/email)
- [ ] Apply member discount
- [ ] Payment method selection (offline)
- [ ] Create order → call `/api/order/instore`
- [ ] Print receipt

#### Day 3: Inventory Management (Inventory Staff)
- [ ] Create `InventoryPage`: table with stock levels
- [ ] Update stock form
- [ ] Create Replenishment Request form
- [ ] Receive Inbound Shipment form
- [ ] Cycle Count form

#### Day 4-5: Manager Dashboard
- [ ] Create `DashboardPage`: revenue chart (Chart.js)
- [ ] Top-selling products widget
- [ ] Low-stock alerts
- [ ] Approve Replenishment Requests list
- [ ] Approve Refund Requests list
- [ ] Export report button → download CSV
- [ ] Add `staff-portal` to docker-compose

### Week 9: Admin Portal

#### Day 1-2: User Management (HQ Admin)
- [ ] Create React project: `admin-portal`
- [ ] Create `UserManagementPage`: table with users
- [ ] Filter by role, status
- [ ] Create/edit user modal
- [ ] Lock/unlock account
- [ ] Reset password
- [ ] Assign roles

#### Day 3: Product Management (HQ Product Manager)
- [ ] Create `ProductManagementPage`: CRUD product
- [ ] Create `CategoryManagementPage`: CRUD category
- [ ] Create `PromotionManagementPage`: create seasonal markdowns

#### Day 4: HQ Supply Chain & Policies
- [ ] Create `SupplyChainPage`: view all replenishment requests
- [ ] Approve/reject requests
- [ ] Create `SecurityPolicyPage`: update lockout, password rules
- [ ] Add `admin-portal` to docker-compose

#### Day 5: Polish & Integration
- [ ] Test all 3 portals together
- [ ] Fix UI bugs
- [ ] Responsive design

---

## ⚫ PHASE 6: QUALITY & DEPLOY (Week 10)

### Day 1-2: Unit Tests
- [ ] Create `IAM.UnitTests` project
- [ ] Write tests for `AuthService`, `TokenService` (≥ 70% coverage)
- [ ] Create `Product.UnitTests`
- [ ] Write tests for `ProductService`, `CategoryService`
- [ ] Create `Order.UnitTests`
- [ ] Write tests for cart logic, order state machine
- [ ] Create `Inventory.UnitTests`
- [ ] Write tests for stock calculations, replenishment flow
- [ ] Run `dotnet test` → all pass

### Day 3: CI/CD Pipeline
- [ ] Create `.gitlab-ci.yml` with stages: build, test, docker-build, docker-push
- [ ] Configure GitLab Container Registry
- [ ] Add cache for NuGet packages
- [ ] Test pipeline: push code → build + test pass
- [ ] Test pipeline: merge to main → images pushed

### Day 4: E2E Testing
- [ ] Write 5 E2E test scenarios (Playwright or Cypress):
  1. Customer Purchase Flow
  2. In-Store POS Flow
  3. Inventory Replenishment Flow
  4. Return & Refund Flow
  5. Loyalty Points Flow
- [ ] Run E2E tests → all pass

### Day 5: Performance & Security Testing
- [ ] Install `k6` (load testing tool)
- [ ] Write performance test script: 150 concurrent users
- [ ] Test `/api/product` → P95 ≤ 4 seconds
- [ ] Test `/api/order/checkout` → P95 ≤ 6 seconds
- [ ] Security tests: SQL injection, JWT tamper, IDOR
- [ ] Fix all critical issues
- [ ] **FINAL TEST:** Full system end-to-end

---

## ✅ DEFINITION OF DONE

### Project is complete when:
- [ ] ✅ All 10 services có full business logic (không còn WeatherForecast)
- [ ] ✅ `docker compose up` chạy toàn bộ (12 services + 10 DBs + RabbitMQ + MailHog)
- [ ] ✅ 3 React portals deployed trong Docker
- [ ] ✅ Unit test coverage ≥ 70% trên Application layer
- [ ] ✅ 5 E2E scenarios pass
- [ ] ✅ Performance test pass: 150 users, P95 ≤ 4s catalog, ≤ 6s checkout
- [ ] ✅ Security tests pass: no auth bypass, no data leakage
- [ ] ✅ GitLab CI/CD pipeline working
- [ ] ✅ README.md hoàn chỉnh với architecture diagram
- [ ] ✅ Zero critical bugs

---

## 📊 PROGRESS TRACKING

| Phase | Start Date | End Date | Status | Progress |
|-------|-----------|----------|--------|----------|
| Phase 0: Critical Fixes | | | ⏸️ Not Started | 0% |
| Phase 1: Infrastructure | | | ⏸️ Not Started | 0% |
| Phase 2: Core Services | | | ⏸️ Not Started | 0% |
| Phase 3: Financial | | | ⏸️ Not Started | 0% |
| Phase 4: Analytics | | | ⏸️ Not Started | 0% |
| Phase 5: Frontend | | | ⏸️ Not Started | 0% |
| Phase 6: QA & Deploy | | | ⏸️ Not Started | 0% |

**Overall Progress:** 0% → Target: 100% in 10 weeks

---

## 🎯 DAILY STANDUP TEMPLATE

**Today I will:**
- [ ] Task 1
- [ ] Task 2
- [ ] Task 3

**Blockers:**
- None / [Describe blocker]

**Yesterday I completed:**
- [List completed tasks]

---

*Last updated: 2025-01-XX*
