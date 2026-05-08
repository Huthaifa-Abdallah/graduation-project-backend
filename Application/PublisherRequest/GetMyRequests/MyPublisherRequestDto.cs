using System;

namespace Application.PublisherRequest.GetMyRequests
{
    public record MyPublisherRequestDto(
        int Id,
        string Type,         // "NewBook", "ModifyBook", "RemoveBook", "GeneralInquiry"
        int? TargetBookId,
        string RequestMessage,
        string Status,       // "Pending", "Approved", "Rejected"
        string? AdminNotes,  // FR-AU9: admin's feedback
        DateTime CreatedAt,
        DateTime? ReviewedAt
    );
}
