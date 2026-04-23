using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Grpc.Core;
using IssueBoard.Grpc;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueService : global::IssueBoard.Grpc.IssueService.IssueServiceBase
{
    private readonly IssuesDbContext _db;

    public IssueService(IssuesDbContext db)
    {
        _db = db;
    }

    public override async Task<GetAllIssuesResponse> GetAllIssues(GetAllIssuesRequest request, ServerCallContext context)
    {
        var issues = await _db.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var response = new GetAllIssuesResponse();
        response.Issues.AddRange(issues.Select(i => i.ToDto()));
        return response;
    }

    public override async Task<IssueDto> GetIssue(GetIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));
        return issue.ToDto();
    }

    public override async Task<IssueDto> CreateIssue(CreateIssueRequest request, ServerCallContext context)
    {
        var issue = request.ToModel();
        _db.Issues.Add(issue);
        await _db.SaveChangesAsync();
        return issue.ToDto();
    }

    public override async Task<IssueDto> UpdateIssue(UpdateIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));

        issue.ApplyUpdate(request);
        await _db.SaveChangesAsync();
        return issue.ToDto();
    }

    public override async Task<DeleteIssueResponse> DeleteIssue(DeleteIssueRequest request, ServerCallContext context)
    {
        var issue = await _db.Issues.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, $"Issue {request.Id} not found"));

        _db.Issues.Remove(issue);
        await _db.SaveChangesAsync();
        return new DeleteIssueResponse { Success = true };
    }
}
