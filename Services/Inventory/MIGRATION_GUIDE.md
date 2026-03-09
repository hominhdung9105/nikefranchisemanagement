# Store.IsActive to Store.Status Migration

## Tổng quan
Migration này chuyển đổi trường `IsActive` (boolean) thành `Status` (enum) trong bảng `Stores`.

## StoreStatus Enum Values
```csharp
public enum StoreStatus : byte
{
    Pending = 1,   // Franchisee vừa tạo, chờ HQ duyệt
    Active = 2,    // HQ đã duyệt, đang hoạt động
    Rejected = 3,  // HQ từ chối
    Inactive = 4   // Tạm ngưng hoạt động
}
```

## Các thay đổi

### 1. Store Entity (`Inventory.Domain/Entities/Store.cs`)
- **Trước**: `public bool IsActive { get; set; } = true;`
- **Sau**: `public StoreStatus Status { get; set; } = StoreStatus.Pending;`

### 2. StoreConfiguration (`Inventory.Infrastructure/Configuration/StoreConfiguration.cs`)
- Cập nhật configuration để sử dụng enum type
- Thay đổi default value từ `true` sang `StoreStatus.Pending`
- Cập nhật index từ `IsActive` sang `Status`

### 3. StoreRepository (`Inventory.Infrastructure/Repositories/StoreRepository.cs`)
- **GetActiveStoresAsync()**: Thay đổi filter từ `s.IsActive` sang `s.Status == StoreStatus.Active`

### 4. DataSeeder (`Inventory.Infrastructure/Persistence/DataSeeder.cs`)
- Cập nhật tất cả stores seed data từ `IsActive = true` sang `Status = StoreStatus.Active`

### 5. Migration (`20260312000000_ConvertIsActiveToStatus.cs`)
Conversion logic:
- `IsActive = true` → `Status = Active (2)`
- `IsActive = false` → `Status = Inactive (4)`

## Cách chạy Migration

### Nếu database chưa tồn tại:
```bash
cd Services/Inventory/Inventory.Infrastructure
dotnet ef database update --startup-project ../Inventory.API
```

### Nếu database đã tồn tại:
Migration sẽ tự động chuyển đổi dữ liệu cũ:
- Stores có `IsActive = true` sẽ thành `Status = Active`
- Stores có `IsActive = false` sẽ thành `Status = Inactive`

```bash
cd Services/Inventory/Inventory.Infrastructure
dotnet ef database update --startup-project ../Inventory.API
```

## Breaking Changes

### API Consumers
Nếu có API nào trả về Store entity, các consumers cần cập nhật:
- **Trước**: `store.IsActive` (boolean)
- **Sau**: `store.Status` (enum: 1=Pending, 2=Active, 3=Rejected, 4=Inactive)

### Query Changes
Code cũ:
```csharp
var activeStores = stores.Where(s => s.IsActive);
```

Code mới:
```csharp
var activeStores = stores.Where(s => s.Status == StoreStatus.Active);
```

## Rollback
Nếu cần rollback, migration có `Down()` method để:
1. Thêm lại column `IsActive`
2. Chuyển đổi data: `Status = Active` → `IsActive = true`, các status khác → `IsActive = false`
3. Xóa column `Status`

```bash
cd Services/Inventory/Inventory.Infrastructure
dotnet ef database update 20260305102136_InitDb --startup-project ../Inventory.API
```

## Lưu ý
- Default value cho stores mới là `StoreStatus.Pending` thay vì `Active`
- Điều này phù hợp với workflow: Franchisee tạo store → HQ duyệt → Status chuyển sang Active
