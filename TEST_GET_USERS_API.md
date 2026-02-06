# Test API GET Users v?i Role Admin

## ?? Yêu c?u
Ng??i dùng ph?i có role **Admin** ?? truy c?p endpoint này.

## ?? Các b??c test

### 1?? T?o Role Admin (n?u ch?a có)
```http
POST https://localhost:49377/api/role
Content-Type: application/json

{
  "name": "Admin",
  "description": "Administrator role"
}
```

### 2?? ??ng ký User
```http
POST https://localhost:49377/api/auth/register
Content-Type: application/json

{
  "username": "admin",
  "email": "admin@example.com",
  "password": "Admin@123"
}
```

### 3?? Gán Role Admin cho User
```http
POST https://localhost:49377/api/user/{userId}/roles
Content-Type: application/json

{
  "roleIds": ["<admin-role-id>"]
}
```

### 4?? Login ?? l?y Access Token
```http
POST https://localhost:49377/api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

**Response:**
```json
{
  "accessToken": "eyJhbGciOiJSUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "..."
}
```

### 5?? G?i API GET Users v?i Token
```http
GET https://localhost:49377/api/user
Authorization: Bearer {accessToken}
```

**Response thành công (200 OK):**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "username": "admin",
    "email": "admin@example.com",
    "status": "Active",
    "createdAt": "2025-02-06T07:11:23.123Z",
    "updatedAt": null,
    "roles": ["Admin"]
  }
]
```

**Response l?i (401 Unauthorized):**
- Không có token ho?c token h?t h?n

**Response l?i (403 Forbidden):**
- User không có role Admin

## ?? Test v?i Swagger/Scalar
1. M? Swagger UI t?i: `https://localhost:49377/scalar/v1`
2. Click **Authorize** và nh?p: `Bearer {accessToken}`
3. G?i endpoint `GET /api/user`

## ?? L?u ý
- Token s? d?ng RS256 (RSA SHA256)
- Role claims ???c embed trong JWT token
- API Gateway c?ng có th? validate token này
