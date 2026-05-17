using Domain.Entities.Report;

namespace Application.Admin.ReportReasons
{
    public record AddReasonRequest(string Label, ReasonAppliesTo AppliesTo);
    public record EditReasonRequest(string Label, ReasonAppliesTo AppliesTo);

    // Admin detail DTO — includes IsActive and IsSystemDefault
    public record ReasonAdminDto(
        int Id,
        string Label,
        string AppliesTo,
        bool IsActive,
        bool IsSystemDefault
    );
}
