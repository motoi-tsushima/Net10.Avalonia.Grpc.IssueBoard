using Api.Grpc.IssueBoard.Models;
using IssueBoard.Grpc;

namespace Api.Grpc.IssueBoard.Mapping;

public static class IssueMapping
{
    public static IssueDto ToDto(this Issue issue)
    {
        return new IssueDto
        {
            Id = issue.Id,
            AuthorName = issue.AuthorName,
            CreatedAt = issue.CreatedAt.ToString("yyyy-MM-ddTHH:mm:ss"),
            Category = issue.Category ?? string.Empty,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Resolution = issue.Resolution ?? string.Empty,
            ResolverName = issue.ResolverName ?? string.Empty,
            ResolvedAt = issue.ResolvedAt.HasValue
                ? issue.ResolvedAt.Value.ToString("yyyy-MM-ddTHH:mm:ss")
                : string.Empty,
        };
    }

    public static Issue ToModel(this CreateIssueRequest request)
    {
        return new Issue
        {
            AuthorName = request.AuthorName,
            Category = string.IsNullOrEmpty(request.Category) ? null : request.Category,
            Title = request.Title,
            Description = request.Description,
            CreatedAt = DateTime.Now,
            Status = 0,
        };
    }

    public static void ApplyUpdate(this Issue issue, UpdateIssueRequest request)
    {
        issue.Category = string.IsNullOrEmpty(request.Category) ? null : request.Category;
        issue.Title = request.Title;
        issue.Description = request.Description;
        issue.Status = request.Status;
        issue.Resolution = string.IsNullOrEmpty(request.Resolution) ? null : request.Resolution;
        issue.ResolverName = string.IsNullOrEmpty(request.ResolverName) ? null : request.ResolverName;
        issue.ResolvedAt = DateTime.Now;
    }
}
