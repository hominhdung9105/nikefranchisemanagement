# Nike Franchise Management System

Hệ thống quản lý chuỗi nhượng quyền Nike được xây dựng theo kiến trúc microservices trên .NET, sử dụng API Gateway, SQL Server, RabbitMQ và các service tách biệt theo domain nghiệp vụ.

## Tổng quan

Repo này bao gồm:

- `ApiGateways/YarpApiGateway`: API Gateway public và internal dựa trên YARP
- `Services/*`: các microservice nghiệp vụ
- `Shared/*`: thư viện dùng chung cho response, security, event bus và integration events
- `env/*`: khóa JWT và cấu hình môi trường hỗ trợ local/dev
- `docker-compose.yml`: khởi động toàn bộ stack cho môi trường development
- `docker-compose.prod.yml`: mẫu compose cho production-like deployment

## Kiến trúc hệ thống

Các service chính hiện có trong hệ thống:

| Service | Port host | Vai trò |
|---|---:|---|
| `api-gateway` | `5000` | Gateway public cho frontend/client |
| `internal-api-gateway` | `5003` | Gateway nội bộ cho service-to-service calls |
| `iam-api` | `5001` | Xác thực, JWT, role, user |
| `product-api` | `5002` | Danh mục sản phẩm, variant, category |
| `order-api` | `5004` | POS order, order lifecycle |
| `inventory-api` | `5005` | Tồn kho cửa hàng, stock transaction |
| `payment-api` | `5006` | Thanh toán cash/VNPay, outbox payment |
| `franchise-api` | `5007` | Hồ sơ nhượng quyền, hợp đồng, site inspection |
| `purchaseorder-api` | `5008` | Purchase order cho cửa hàng/nhượng quyền |
| `reporting-api` | `5009` | Dashboard, báo cáo, royalty reporting |
| `mail-api` | `5010` | Gửi email và consume mail events |
| `shift-api` | `5011` | Quản lý ca làm việc |
| `profile-api` | `5012` | Profile nội bộ cho staff/franchisee/consultant |
| `sqlserver` | `1434 -> 1433` | CSDL SQL Server |
| `rabbitmq` | `5672`, `15672` | Message broker + management UI |
| `mailhog` | `1025`, `8025` | SMTP catcher cho development |

Luồng giao tiếp chính:

- Client/frontend gọi vào `api-gateway`
- Service nội bộ gọi qua `internal-api-gateway`
- Xác thực dùng JWT RS256 do `iam-api` phát hành
- Event bất đồng bộ đi qua RabbitMQ
- Các service dùng SQL Server riêng theo database riêng

## Cấu trúc solution

Mỗi service thường theo mô hình 4 lớp:

- `*.API`
- `*.Application`
- `*.Domain`
- `*.Infrastructure`

Các domain hiện có:

- IAM
- Product
- Profile
- Order
- Inventory
- Payment
- Franchise
- PurchaseOrder
- Reporting
- Shift
- Mail

Shared libraries:

- `Shared.Common`
- `Shared.EventBus`
- `Shared.IntegrationEvents`

## Công nghệ sử dụng

- .NET
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- RabbitMQ
- YARP Reverse Proxy
- Docker / Docker Compose
- JWT RS256
- MailHog cho môi trường dev
- Cloudinary cho upload hình ảnh
- VNPay cho thanh toán online

## Yêu cầu môi trường

Trước khi chạy hệ thống, cần có:

- Docker Desktop hoặc Docker Engine
- .NET SDK phù hợp với repo
- SQL Server chỉ cần khi không chạy bằng Docker Compose
- PowerShell hoặc terminal tương đương

## Cấu hình môi trường

1. Tạo file `.env` từ mẫu:

```powershell
Copy-Item .env.example .env
```

2. Cập nhật các biến quan trọng trong `.env`:

- `DB_SA_PASSWORD`
- `IAM_DB_CONNECTION`
- `PRODUCT_DB_CONNECTION`
- `PROFILE_DB_CONNECTION`
- `ORDER_DB_CONNECTION`
- `INVENTORY_DB_CONNECTION`
- `PAYMENT_DB_CONNECTION`
- `FRANCHISE_DB_CONNECTION`
- `PURCHASEORDER_DB_CONNECTION`
- `REPORTING_DB_CONNECTION`
- `SHIFT_DB_CONNECTION`
- `JWT_ISSUER`
- `JWT_AUDIENCE`
- `INTERNAL_API_KEY`
- `SMTP_*`
- `CLOUDINARY_*`
- `VNPAY_*`

3. Đảm bảo các file khóa JWT tồn tại:

- `env/iam/private.pem`
- `env/iam/public.pem`
- `env/gateway/public.pem`

## Chạy toàn bộ hệ thống bằng Docker Compose

Khởi động toàn bộ stack:

```powershell
docker compose up --build
```

Chạy detached:

```powershell
docker compose up --build -d
```

Dừng hệ thống:

```powershell
docker compose down
```

Dừng và xóa volume:

```powershell
docker compose down -v
```

## Endpoint và công cụ hữu ích

- Public gateway: [http://localhost:5000](http://localhost:5000)
- Internal gateway: [http://localhost:5003](http://localhost:5003)
- RabbitMQ UI: [http://localhost:15672](http://localhost:15672)
- MailHog UI: [http://localhost:8025](http://localhost:8025)

Một số health endpoint:

- `http://localhost:5004/health`
- `http://localhost:5005/health`
- `http://localhost:5006/health`
- `http://localhost:5007/health`
- `http://localhost:5008/health`
- `http://localhost:5009/health`

## Chạy service riêng lẻ

Bạn có thể build/run từng service riêng bằng `dotnet` nếu đã có hạ tầng phụ trợ:

```powershell
dotnet run --project Services/IAM/IAM.API/IAM.API.csproj
dotnet run --project Services/Order/Order.API/Order.API.csproj
dotnet run --project Services/Inventory/Inventory.API/Inventory.API.csproj
```

Lưu ý:

- Khi chạy local không qua Docker, cần tự cấu hình connection string, RabbitMQ, JWT key path và các service URL
- Nhiều service phụ thuộc `internal-api-gateway` cho các lời gọi nội bộ

## Bảo mật và cấu hình nội bộ

- Hệ thống dùng JWT RS256
- Các endpoint nội bộ được bảo vệ bằng `InternalApi__Key`
- Không commit secret thật vào repo
- Nên dùng biến môi trường hoặc secret manager cho production

Khuyến nghị:

- Thay toàn bộ giá trị placeholder trong `.env`
- Xoay vòng key nếu secret từng bị lộ
- Giới hạn CORS theo domain frontend thực tế trước khi deploy production

## Database và migration

Phần lớn service sẽ tự chạy migration/seed khi khởi động.

Nếu cần thao tác thủ công:

```powershell
dotnet ef database update --project Services/Order/Order.Infrastructure/Order.Infrastructure.csproj --startup-project Services/Order/Order.API/Order.API.csproj
```

Bạn có thể áp dụng tương tự cho các service khác bằng cách thay đường dẫn project.

## Messaging

RabbitMQ được dùng cho các integration event giữa service, ví dụ:

- Order completion events
- Mail request events
- Franchise/IAM integration events
- Payment outbox dispatch

Nếu event-driven flow không hoạt động:

- Kiểm tra `rabbitmq` đã healthy
- Kiểm tra log startup của service consumer
- Kiểm tra exchange/queue và credentials RabbitMQ

## Tài liệu thư mục

```text
ApiGateways/
  YarpApiGateway/
Services/
  IAM/
  Product/
  Profile/
  Order/
  Inventory/
  Payment/
  Franchise/
  PurchaseOrder/
  Reporting/
  Shift/
  Mail/
Shared/
  Shared.Common/
  Shared.EventBus/
  Shared.IntegrationEvents/
env/
docker-compose.yml
docker-compose.prod.yml
FranchiseSupplyChain.slnx
```

## Troubleshooting

### 1. Service không lên sau khi `docker compose up`

- Kiểm tra `docker compose logs <service-name>`
- Kiểm tra file `.env`
- Kiểm tra các file `.pem` đã mount đúng
- Kiểm tra SQL Server và RabbitMQ đã healthy

### 2. Lỗi xác thực JWT

- Xác nhận `JWT_ISSUER` và `JWT_AUDIENCE` đồng nhất giữa IAM, gateway và các service
- Xác nhận `public.pem` / `private.pem` đúng cặp khóa

### 3. Gọi nội bộ giữa các service bị 403

- Kiểm tra `INTERNAL_API_KEY`
- Kiểm tra service đang gọi qua `internal-api-gateway`

### 4. Email không gửi

- Dev: kiểm tra MailHog tại `http://localhost:8025`
- Prod: kiểm tra `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`

### 5. Build hoặc restore solution lỗi

- Kiểm tra .NET SDK đang dùng
- Chạy `dotnet restore`
- Kiểm tra quyền ghi thư mục cache/local của `dotnet`

## Trạng thái hiện tại

Repo đang phù hợp để:

- phát triển local theo mô hình microservices
- chạy end-to-end qua Docker Compose
- triển khai CI/CD lên GitLab sau khi bổ sung biến môi trường và secret an toàn

## Đề xuất khi push lên GitLab

- Thêm GitLab CI variables cho toàn bộ secret
- Không dùng credential mặc định trong file tracked
- Tách README frontend và backend nếu sau này repo mở rộng
- Bổ sung sơ đồ kiến trúc và sequence diagram cho các flow chính

---

Nếu cần, mình có thể làm tiếp:

- `README` tiếng Anh cho GitLab/portfolio
- phần `Architecture` dạng sơ đồ Mermaid
- phần `API Quick Start` với ví dụ login và gọi qua gateway
