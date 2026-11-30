using GymManagement.Server.Core.DTOs.Billing;
using GymManagement.Server.Core.DTOs.CheckIn;
using GymManagement.Server.Core.DTOs.Identity;
using GymManagement.Server.Core.DTOs.Members;
using GymManagement.Server.Core.DTOs.Packages;
using GymManagement.Server.Core.DTOs.PT;
using GymManagement.Server.Core.DTOs.PTSchedules;
using GymManagement.Server.Core.DTOs.Reports;
using GymManagement.Server.Core.DTOs.Settings;
using GymManagement.Server.Core.DTOs;

namespace GymManagement.Desktop.Services.Api;

public interface IApiClient
{
    // Auth & Session
    Task<LoginResponse> LoginAsync(LoginRequest request);

    // CheckIn & Real-time Monitoring (UC03)
    Task<CheckInResponse> CheckInAsync(CheckInRequest request);
    Task<IReadOnlyList<CheckInLogDto>> GetTodayLogsAsync(string? searchQuery = null, string? statusFilter = null);
    Task<int> GetTodayAttendanceCountAsync();

    // Member Lifecycle (UC02, UC09)
    Task<IReadOnlyList<MemberDto>> GetMembersAsync(string? query = null);
    Task<MemberProfileResponse> RegisterMemberAsync(RegisterMemberRequest request);
    Task<MemberProfileResponse> UpdateMemberProfileAsync(string userName, UpdateMemberRequest request);
    Task<SubscriptionDetailResponse> RenewSubscriptionAsync(string userName, RenewSubscriptionRequest request);
    Task<SubscriptionDetailResponse> UpgradeSubscriptionAsync(string userName, UpgradeSubscriptionRequest request);
    Task<bool> FreezeSubscriptionAsync(FreezeSubscriptionRequest request);
    Task<bool> CancelSubscriptionAsync(CancelSubscriptionRequest request);
    Task<InBodyMetricDto> RecordInBodyMetricAsync(InBodyEntryRequest request);

    // Packages & POS Billing (UC05, UC07)
    Task<IReadOnlyList<PackagePlanDto>> GetPackagePlansAsync(bool includeInactive = false);
    Task<IReadOnlyList<InvoiceDto>> GetInvoicesAsync(string? searchQuery = null, DateTime? fromDate = null, DateTime? toDate = null);
    Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceRequest request);
    Task<VietQrPayloadDto> GenerateVietQrAsync(string invoiceCode, decimal amount, string transferContent);
    Task<InvoiceDto> ConfirmPaymentAsync(string invoiceCode);
    Task<InvoiceDto> RefundInvoiceAsync(string invoiceCode, decimal refundAmount, string reason);

    // PT Services (UC04)
    Task<IReadOnlyList<PtSessionSlotDto>> GetPtScheduleSlotsAsync(DateTime startDate, DateTime endDate);
    Task<PtSessionSlotDto> BookPtSlotAsync(BookPtSlotRequest request);
    Task<bool> AssignPtAsync(AssignPtRequest request);
    Task<IReadOnlyList<PtProfileDto>> GetTrainersAsync(bool? activeOnly = null);
    Task<PtProfileDto> SaveTrainerAsync(SavePtProfileRequest request);
    Task<bool> ConfirmSessionResultAsync(ConfirmSessionResultRequest request);

    // Reports & BI (UC06)
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
    Task<RevenueReportDto> GetRevenueReportAsync(DateOnly? fromDate = null, DateOnly? toDate = null, string? paymentMethod = null, string? planId = null);
    Task<MemberFluctuationReportDto> GetMemberFluctuationReportAsync(DateOnly? fromDate = null, DateOnly? toDate = null);
    Task<CheckInTrafficReportDto> GetCheckInTrafficReportAsync(DateOnly? fromDate = null, DateOnly? toDate = null);
    Task<PtPerformanceReportDto> GetPtPerformanceReportAsync(DateOnly? fromDate = null, DateOnly? toDate = null, string? trainerId = null);
    Task<byte[]> ExportExcelReportAsync(string? reportType = "REVENUE", DateTime? fromDate = null, DateTime? toDate = null);
    Task<byte[]> ExportPdfReportAsync(string? reportType = "REVENUE", DateTime? fromDate = null, DateTime? toDate = null);

    // Staff RBAC (UC07)
    Task<IReadOnlyList<UserSessionDto>> GetUsersAsync();
    Task<IReadOnlyList<RoleDto>> GetRolesAsync();
    Task<bool> ToggleUserLockAsync(string userId);
    Task<UserSessionDto> UpdateUserAsync(string userName, UpdateUserRequest request);
    Task<bool> SetUserStatusAsync(string userName, string status);
    Task<PackagePlanDto> CreatePackagePlanAsync(PackagePlanDto plan);
    Task<PackagePlanDto> UpdatePackagePlanAsync(string planId, UpdatePackagePlanRequest request);
    Task<DeletePackageResultDto> DeletePackagePlanAsync(string planId);
    Task<UserSessionDto> CreateUserAsync(string fullName, string email, string phone, string username, string role, string password, byte? gender = null);
}
