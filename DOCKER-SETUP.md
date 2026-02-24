# Docker Setup Guide - Nike Franchise Management System

## Yêu cầu

- Docker Desktop 4.x hoặc mới hơn
- Docker Compose V2
- Ít nhất 8GB RAM khả dụng
- Ít nhất 20GB dung lượng đĩa trống

## Cấu trúc JWT Keys

Hệ thống sử dụng **RS256** (RSA Signature với SHA-256) để sign và verify JWT tokens:

```
env/
├── iam/
│   ├── private.pem  # Private key để sign tokens (chỉ IAM service)
│   └── public.pem   # Public key để verify tokens
└── gateway/
    └── public.pem   # Public key để verify tokens (API Gateway)
```

### Quan trọng:
- **Private key** chỉ có trong IAM service (sign tokens)
- **Public key** được share cho IAM và Gateway (verify tokens)
- Keys đã được mount vào Docker containers thông qua volumes (read-only)

## Cài đặt

### 1. Clone Repository

```bash
git clone https://gitlab.com/gr3_net02/nikefranchisemanagement.git
cd nikefranchisemanagement
```

### 2. Cấu hình Environment Variables

Copy file template và điền thông tin:

```bash
cp .env.example .env
```

Chỉnh sửa file `.env` với thông tin của bạn. **Lưu ý:** Bạn không cần cấu hình `JWT_SECRET_KEY` vì hệ thống đang dùng RS256 với key files.

### 3. Kiểm tra JWT Keys

Đảm bảo các key files tồn tại:

```bash
# Kiểm tra keys
ls -la env/iam/
ls -la env/gateway/
```

Bạn sẽ thấy:
- `env/iam/private.pem` - Private key cho IAM service
- `env/iam/public.pem` - Public key cho IAM service
- `env/gateway/public.pem` - Public key cho Gateway

### 4. Build và Chạy Services

```bash
# Build tất cả images
docker-compose build

# Chạy tất cả services
docker-compose up -d

# Xem logs
docker-compose logs -f

# Xem logs của service cụ thể
docker-compose logs -f iam-api
```

### 5. Kiểm tra Health Status

```bash
# Kiểm tra tất cả containers
docker-compose ps

# Kiểm tra health của từng service
curl http://localhost:5001/health  # IAM Service
curl http://localhost:5002/health  # Product Service
curl http://localhost:5000/health  # API Gateway
```

## Các Services và Ports

| Service | Internal Port | External Port | Description |
|---------|---------------|---------------|-------------|
| API Gateway | 8080 | 5000 | Điểm vào chính |
| IAM API | 8080 | 5001 | Authentication & Authorization |
| Product API | 8080 | 5002 | Product Management |
| UserProfile API | 8080 | 5003 | User Profile Management |
| Order API | 8080 | 5004 | Order Processing |
| Inventory API | 8080 | 5005 | Inventory Management |
| Payment API | 8080 | 5006 | Payment Processing |
| Loyalty API | 8080 | 5007 | Loyalty Program |
| SupplyRequest API | 8080 | 5008 | Supply Request Management |
| Reporting API | 8080 | 5009 | Reporting & Analytics |
| SQL Server | 1433 | 1433 | Database |
| RabbitMQ | 5672 | 5672 | Message Broker |
| RabbitMQ UI | 15672 | 15672 | Management Interface |
| MailHog SMTP | 1025 | 1025 | Email Testing |
| MailHog UI | 8025 | 8025 | Email Web Interface |

## Truy cập Services

### API Gateway (Recommended)
```
http://localhost:5000
```

### Direct Service Access (Development Only)
```
http://localhost:5001  # IAM
http://localhost:5002  # Product
http://localhost:5003  # UserProfile
...
```

### Management UIs
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **MailHog UI**: http://localhost:8025

## Common Commands

### Stop tất cả services
```bash
docker-compose down
```

### Stop và xóa volumes (reset database)
```bash
docker-compose down -v
```

### Rebuild một service cụ thể
```bash
docker-compose build iam-api
docker-compose up -d iam-api
```

### Xem logs của một service
```bash
docker-compose logs -f iam-api
```

### Restart một service
```bash
docker-compose restart iam-api
```

### Exec vào container
```bash
docker-compose exec iam-api bash
```

## Troubleshooting

### Lỗi: "Cannot find key files"

**Nguyên nhân:** Docker container không thể đọc key files.

**Giải pháp:**
1. Kiểm tra keys tồn tại:
   ```bash
   ls -la env/iam/private.pem
   ls -la env/iam/public.pem
   ls -la env/gateway/public.pem
   ```

2. Kiểm tra permissions:
   ```bash
   chmod 644 env/iam/*.pem
   chmod 644 env/gateway/*.pem
   ```

3. Kiểm tra volumes trong docker-compose.yml:
   ```yaml
   volumes:
     - ./env/iam/private.pem:/app/keys/private.pem:ro
     - ./env/iam/public.pem:/app/keys/public.pem:ro
   ```

### Lỗi: "Connection refused" khi connect đến SQL Server

**Giải pháp:**
```bash
# Đợi SQL Server khởi động hoàn toàn
docker-compose logs sqlserver

# Kiểm tra health check
docker-compose ps sqlserver
```

### Lỗi: Service không start

**Giải pháp:**
```bash
# Xem logs chi tiết
docker-compose logs -f [service-name]

# Rebuild từ đầu
docker-compose down
docker-compose build --no-cache [service-name]
docker-compose up -d
```

### Reset toàn bộ hệ thống

```bash
# Stop và xóa tất cả
docker-compose down -v

# Xóa images
docker-compose down --rmi all -v

# Build lại từ đầu
docker-compose build --no-cache
docker-compose up -d
```

## Database Migrations

Các migrations sẽ tự động chạy khi services khởi động lần đầu. Nếu cần chạy thủ công:

```bash
# Exec vào IAM container
docker-compose exec iam-api bash

# Chạy migrations
dotnet ef database update
```

## Production Considerations

### Security
- [ ] Thay đổi tất cả passwords mặc định
- [ ] Generate keys mới cho production
- [ ] Enable HTTPS/TLS
- [ ] Cấu hình firewall rules
- [ ] Use Docker secrets cho sensitive data

### Performance
- [ ] Tối ưu resource limits cho containers
- [ ] Enable Redis cache
- [ ] Cấu hình connection pooling
- [ ] Monitor resource usage

### Monitoring
- [ ] Setup logging aggregation (ELK, Seq)
- [ ] Configure Application Insights
- [ ] Setup health check monitoring
- [ ] Configure alerts

## Generating New Keys (Optional)

Nếu bạn cần generate keys mới:

```bash
# Generate private key (RSA 2048 bit)
openssl genrsa -out env/iam/private.pem 2048

# Extract public key từ private key
openssl rsa -in env/iam/private.pem -outform PEM -pubout -out env/iam/public.pem

# Copy public key cho Gateway
cp env/iam/public.pem env/gateway/public.pem
```

## Support

Nếu gặp vấn đề:
1. Kiểm tra logs: `docker-compose logs -f`
2. Kiểm tra `.env` file configuration
3. Đảm bảo Docker có đủ resources (RAM, CPU)
4. Kiểm tra key files tồn tại và có permissions đúng
