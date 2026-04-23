using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Net10.Avalonia.Grpc.IssueBoard.Services;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueDeleteViewModel : ViewModelBase
{
    private readonly IssueApiService _api;
    private readonly Action<object> _navigate;
    private readonly int _id;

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

    public IssueDeleteViewModel(IssueApiService api, Action<object> navigate, int id)
    {
        _api = api;
        _navigate = navigate;
        _id = id;
    }

    public async Task LoadAsync()
    {
        try
        {
            var dto = await _api.GetIssueAsync(_id);
            Id = dto.Id;
            AuthorName = dto.AuthorName;
            CreatedAt = TryFormatDate(dto.CreatedAt, "yyyy/MM/dd HH:mm:ss");
            Category = dto.Category;
            Title = dto.Title;
            Description = dto.Description;
            StatusText = IssueItemViewModel.GetStatusText(dto.Status);
            Resolution = dto.Resolution;
            ResolverName = dto.ResolverName;
            ResolvedAt = TryFormatDate(dto.ResolvedAt, "yyyy/MM/dd HH:mm:ss");
            OnPropertyChanged(string.Empty);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"データの読み込みに失敗しました: {ex.Message}";
        }
    }

    private static string TryFormatDate(string iso, string format)
    {
        if (string.IsNullOrEmpty(iso)) return string.Empty;
        return DateTime.TryParse(iso, out var dt) ? dt.ToString(format) : iso;
    }

    [RelayCommand]
    private async Task ExecuteDelete()
    {
        try
        {
            await _api.DeleteIssueAsync(_id);
            _navigate(new IssueListViewModel(_api, _navigate));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"削除に失敗しました: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Back()
    {
        _navigate(new IssueDetailViewModel(_api, _navigate, _id));
    }
}
