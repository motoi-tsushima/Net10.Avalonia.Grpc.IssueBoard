using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IssueBoard.Grpc;
using Net10.Avalonia.Grpc.IssueBoard.Services;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueDetailViewModel : ViewModelBase
{
    private readonly IssueApiService _api;
    private readonly Action<object> _navigate;

    public int Id { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public string CreatedAt { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string StatusText { get; private set; } = string.Empty;
    public string Resolution { get; private set; } = string.Empty;
    public string ResolverName { get; private set; } = string.Empty;
    public string ResolvedAt { get; private set; } = string.Empty;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public IssueDetailViewModel(IssueApiService api, Action<object> navigate, int id)
    {
        _api = api;
        _navigate = navigate;
        Id = id;
    }

    public async Task LoadAsync()
    {
        try
        {
            var dto = await _api.GetIssueAsync(Id);
            ApplyDto(dto);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"データの読み込みに失敗しました: {ex.Message}";
        }
    }

    private void ApplyDto(IssueDto dto)
    {
        Id = dto.Id;
        AuthorName = dto.AuthorName;
        CreatedAt = TryFormatDate(dto.CreatedAt, "yyyy/MM/dd HH:mm:ss");
        Category = string.IsNullOrEmpty(dto.Category) ? "-" : dto.Category;
        Title = dto.Title;
        Description = dto.Description;
        StatusText = IssueItemViewModel.GetStatusText(dto.Status);
        Resolution = dto.Resolution;
        ResolverName = dto.ResolverName;
        ResolvedAt = TryFormatDate(dto.ResolvedAt, "yyyy/MM/dd HH:mm:ss");
        OnPropertyChanged(string.Empty);
    }

    private static string TryFormatDate(string iso, string format)
    {
        if (string.IsNullOrEmpty(iso)) return string.Empty;
        return DateTime.TryParse(iso, out var dt) ? dt.ToString(format) : iso;
    }

    [RelayCommand]
    private void Edit()
    {
        _navigate(new IssueEditViewModel(_api, _navigate, Id));
    }

    [RelayCommand]
    private void Delete()
    {
        _navigate(new IssueDeleteViewModel(_api, _navigate, Id));
    }

    [RelayCommand]
    private void Back()
    {
        _navigate(new IssueListViewModel(_api, _navigate));
    }
}
