# Contract PDF Generation Feature

## Overview
Tính năng tự động tạo file PDF hợp đồng khi tạo contract mới. PDF sẽ chứa đầy đủ thông tin về franchisee, chi tiết hợp đồng, kết quả khảo sát địa điểm (site inspection), và thông tin gói franchise.

## Features Implemented

### 1. PDF Generation Service
- **Location**: `Services/Franchise/Franchise.Infrastructure/Services/PdfGeneratorService.cs`
- **Technology**: QuestPDF (Community License - Free)
- **Sections in PDF**:
  - Contract Information (Code, Region, Duration, Royalty Rate)
  - Franchisee Information (Name, Email, Phone, National ID)
  - Site Inspection Details (Address, Area, Ownership, etc.)
  - Franchise Package Details (Name, Fee, Description)
  - Terms and Conditions
  - Signature Section

### 2. Auto PDF Creation
- Khi tạo contract qua `POST /api/admin/franchise/contracts`:
  - PDF được tạo tự động
  - Upload lên Cloudinary
  - URL được lưu vào `FranchiseContract.ContractFileUrl`

### 3. Download PDF Endpoint
```
GET /api/admin/franchise/contracts/{id}/download-pdf
```
- Download PDF trực tiếp
- Không cần authentication (tùy chọn có thể thêm)

## Technical Details

### Dependencies Added
```xml
<PackageReference Include="QuestPDF" Version="2024.12.3" />
```

### New Interfaces & Services
1. `IPdfGeneratorService` - Generate PDF contract
2. `IImageStorageService` - Moved to Application layer for reusability
3. `ContractPdfData` - DTO chứa data cho PDF

### Database Changes
- Sử dụng field `ContractFileUrl` có sẵn trong `FranchiseContract` entity

### Storage
- PDF được upload lên Cloudinary dưới dạng "raw file" (không phải image)
- Stored in folder: `nike-franchise/` (configurable)

## Usage Example

### Create Contract with Auto PDF
```bash
POST /api/admin/franchise/contracts
Authorization: Bearer {admin_token}
Content-Type: application/json

{
  "franchiseeId": "guid",
  "applicationId": "guid",
  "startDate": "2025-01-01T00:00:00Z"
}
```

Response will include `contractFileUrl`:
```json
{
  "succeeded": true,
  "data": {
    "id": "guid",
    "code": "FC-2025-001",
    "contractFileUrl": "https://res.cloudinary.com/.../contract_FC-2025-001.pdf",
    ...
  }
}
```

### Download PDF
```bash
GET /api/admin/franchise/contracts/{contractId}/download-pdf
Authorization: Bearer {admin_token}
```

Returns: PDF file with name `contract_{id}_{timestamp}.pdf`

## Error Handling
- Nếu PDF generation fail, contract vẫn được tạo thành công
- Error được log nhưng không làm fail toàn bộ transaction
- ContractFileUrl sẽ là null nếu PDF generation thất bại

## Configuration

### Cloudinary Settings (appsettings.json)
```json
{
  "Cloudinary": {
    "CloudName": "your-cloud-name",
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret",
    "Folder": "nike-franchise",
    "MaxFileSizeBytes": 10485760
  }
}
```

## Future Enhancements
- [ ] Email PDF to franchisee automatically
- [ ] Versioning for contract PDFs
- [ ] Custom PDF templates per package type
- [ ] Digital signature integration
- [ ] Multi-language support
- [ ] PDF watermark for draft contracts

## Testing
1. Create a contract via API
2. Check `contractFileUrl` in response
3. Download PDF via download endpoint
4. Verify all sections are populated correctly
5. Check Cloudinary dashboard for uploaded file

## Notes
- QuestPDF Community License is free for:
  - Companies with < $1M USD annual gross revenue
  - Personal/non-commercial projects
  - Evaluation purposes
- For enterprise use, consider QuestPDF Professional license
