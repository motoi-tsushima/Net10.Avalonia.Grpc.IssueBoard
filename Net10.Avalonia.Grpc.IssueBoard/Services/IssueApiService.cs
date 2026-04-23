using Grpc.Net.Client;
using IssueBoard.Grpc;

namespace Net10.Avalonia.Grpc.IssueBoard.Services;

public class IssueApiService
{
    private readonly IssueService.IssueServiceClient _client;

    public IssueApiService(string grpcAddress)
    {
        var channel = GrpcChannel.ForAddress(grpcAddress);
        _client = new IssueService.IssueServiceClient(channel);
    }

    public async Task<List<IssueDto>> GetAllIssuesAsync()
    {
        var response = await _client.GetAllIssuesAsync(new GetAllIssuesRequest());
        return [.. response.Issues];
    }

    public async Task<IssueDto> GetIssueAsync(int id)
    {
        return await _client.GetIssueAsync(new GetIssueRequest { Id = id });
    }

    public async Task<IssueDto> CreateIssueAsync(CreateIssueRequest request)
    {
        return await _client.CreateIssueAsync(request);
    }

    public async Task<IssueDto> UpdateIssueAsync(UpdateIssueRequest request)
    {
        return await _client.UpdateIssueAsync(request);
    }

    public async Task DeleteIssueAsync(int id)
    {
        await _client.DeleteIssueAsync(new DeleteIssueRequest { Id = id });
    }
}
