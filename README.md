## 📚 Project Documentation

**Project Name:** Gym Management System

**Team Members:**
* Thái Đặng Quốc Bảo - 3124411036
* Phạm Phước Vĩnh Quang - 3124411247
* Nguyễn Tấn Phát - 3124411217
* Trần Trung Hậu - 3124411088

### 📄 Design Documents

| Document | Link |
|:---|:---:|
| **Overview Document** | [View Document](https://docs.google.com/document/d/1QW2j_QWIcY97w5jW84GjD1Fj0XdzOzjBPBQmrCD9M7Q/edit?tab=t.0) |
| **Interface Design** | [View Document](https://docs.google.com/document/d/17DyeMmIFLz4nPCu7zo3Mt2T_hQkk2ix8jLIUOwxTHjI/edit?tab=t.0#heading=h.tsmovoel48pq) |
| **Data Design** | [View Document](https://docs.google.com/document/d/1VAPL6OCQwVqjHJsxSVjePiBuLhOoRjypziIoaO5fvF4/edit?tab=t.0#heading=h.r6rg6wdkjfp4) |

### 📊 Presentation & Specifications

| Document | Link |
|:---|:---:|
| **Presentation Slides** | [View Slides](https://docs.google.com/presentation/d/1SRbOl3II7KuQT3qXWdOeTzwbCZtPpHV6rfdlqoGCIuo/edit?slide=id.h4a913260f9f5cd8f_1_6#slide=id.h4a913260f9f5cd8f_1_6) |
| **Danh sách Use Case** | [View Spreadsheet](https://docs.google.com/spreadsheets/d/1Pzvb92Jf3h4KDfjzdzQ9Jm9gZLRu4Z1iaXTyozbjGBE/edit?gid=1162415429#gid=1162415429) |
| **Danh sách giao diện (UI)** | [View Spreadsheet](https://docs.google.com/spreadsheets/d/1k136CJsW4ulJpq7mN9SkTWFtTK_VWEuymRmd48X1eBE/edit?gid=938216071#gid=938216071) |

---

## 🛠️ Thiết lập môi trường & Chạy đồ án

### 1. Yêu cầu môi trường
- **.NET 8 SDK** (từ 8.0 trở lên).
- **Windows 10/11** (bắt buộc nếu build và chạy ứng dụng Desktop WinUI 3).
- **Docker Desktop** (để chạy Microsoft SQL Server 2022).

### 2. Chạy nhanh bằng script PowerShell (khuyến nghị)
Từ thư mục gốc của repository, mở PowerShell để thiết lập tự động Docker SQL Server, nạp `init_docker_db.sql`, khôi phục gói NuGet và tin cậy chứng chỉ HTTPS:

```powershell
.\scripts\setup-env.ps1
```

Sau khi thiết lập xong, mở 3 cửa sổ PowerShell riêng để chạy từng thành phần:

```powershell
.\scripts\run-api.ps1        # Backend API (thêm -Profile https nếu mở Swagger HTTPS)
.\scripts\run-web.ps1        # Web Portal Blazor (thêm -UseMockApi nếu chạy không cần Backend)
.\scripts\run-desktop.ps1    # Desktop WinUI 3 x64 (thêm -UseMockApi nếu chạy không cần Backend)
```

### 3. Thiết lập & chạy thủ công (tham khảo)
Nếu không dùng script, có thể chạy lần lượt các lệnh sau:

- **Khởi tạo Docker SQL Server & nạp database:**
  ```powershell
  docker pull mcr.microsoft.com/mssql/server:2022-latest
  docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=SqlServer@2026" `
    -p 1433:1433 --name mssql -d mcr.microsoft.com/mssql/server:2022-latest
  .\scripts\setup-docker-db.ps1 -ContainerName mssql
  ```
- **Khôi phục gói & Build:**
  ```powershell
  dotnet restore GymManagement.sln
  dotnet build src/Server/GymManagement.Server.Api/GymManagement.Server.Api.csproj --no-restore
  dotnet build src/Client/GymManagement.Web/GymManagement.Web.csproj --no-restore
  dotnet build src/Client/GymManagement.Desktop/GymManagement.Desktop.csproj --no-restore -p:Platform=x64
  ```
- **Khởi chạy thủ công:**
  - Backend API: `dotnet run --project src/Server/GymManagement.Server.Api --launch-profile http` (Swagger: `http://localhost:5000/swagger`, hoặc `--launch-profile https` tại `https://localhost:7252/swagger`)
  - Web Portal: `dotnet run --project src/Client/GymManagement.Web --launch-profile http` (`http://localhost:5098`)
  - Desktop App: `dotnet run --project src/Client/GymManagement.Desktop -p:Platform=x64`

### 4. Chạy kiểm thử

```powershell
dotnet test tests/GymManagement.Server.UnitTests/GymManagement.Server.UnitTests.csproj
dotnet test tests/GymManagement.Server.ApiTests/GymManagement.Server.ApiTests.csproj
dotnet test tests/GymManagement.Server.DataTests/GymManagement.Server.DataTests.csproj
```

### 5. Tài khoản mẫu
- **SuperAdmin (Desktop):** `admin` / `admin123`
- **Huấn luyện viên PT (Web):** `pt01` / `trainer123`
