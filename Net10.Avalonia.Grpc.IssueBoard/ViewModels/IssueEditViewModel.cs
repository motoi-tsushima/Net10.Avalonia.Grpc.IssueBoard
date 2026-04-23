using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IssueBoard.Grpc;
using Net10.Avalonia.Grpc.IssueBoard.Services;
using System.Collections.ObjectModel;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueEditViewModel : ViewModelBase
{
    private readonly IssueApiService _api;
    private readonly Action<object> _navigate;
    private readonly int _id;

    public string AuthorName { get; private set; } = string.Empty;
    public string CreatedAt { get; private set; } = string.Empty;

    [ObservableProperty] private string _category = string.Empty;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private int _selectedStatusIndex;
    [ObservableProperty] private string _resolution = string.Empty;
    [ObservableProperty] private string _resolverName = string.Empty;
    [ObservableProperty] private string _resolvedAt = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public ObservableCollection<string> StatusOptions { get; } =
        ["未着手", "着手中", "解決失敗", "課題確認不能", "解決済み"];

    public IssueEditViewModel(IssueApiService api, Action<object> navigate, int id)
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
            AuthorName = dto.AuthorName;
            CreatedAt = DateTime.TryParse(dto.CreatedAt, out var dt)
                ? dt.ToString("yyyy/MM/dd HH:mm:ss") : dto.CreatedAt;
            Category = dto.Category;
            Title = dto.Title;
            Description = dto.Description;
            SelectedStatusIndex = dto.Status;
            Resolution = dto.Resolution;
            ResolverName = dto.ResolverName;
            ResolvedAt = string.IsNullOrEmpty(dto.ResolvedAt) ? string.Empty
                : (DateTime.TryParse(dto.ResolvedAt, out var rdt) ? rdt.ToString("yyyy/MM/dd HH:mm:ss") : dto.ResolvedAt);
            OnPropertyChanged(string.Empty);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"データの読み込みに失敗しました: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task ExecuteUpdate()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(Title)) { ErrorMessage = "課題タイトルは必須です。"; return; }
        if (Title.Length > 100) { ErrorMessage = "課題タイトルは100文字以内で入力してください。"; return; }
        if (string.IsNullOrWhiteSpace(Description)) { ErrorMessage = "課題の文面は必須です。"; return; }
        if (Description.Length > 2000) { ErrorMessage = "課題の文面は2000文字以内で入力してください。"; return; }
        if (Category.Length > 30) { ErrorMessage = "カテゴリ名は30文字以内で入力してください。"; return; }
        if (Resolution.Length > 2000) { ErrorMessage = "解決の文面は2000文字以内で入力してください。"; return; }
        if (ResolverName.Length > 50) { ErrorMessage = "解決担当者名は50文字以内で入力してください。"; return; }

        try
        {
            var req = new UpdateIssueRequest
            {
                Id = _id,
                Category = Category,
                Title = Title,
                Description = Description,
                Status = SelectedStatusIndex,
                Resolution = Resolution,
                ResolverName = ResolverName,
            };
            await _api.UpdateIssueAsync(req);
            _navigate(new IssueDetailViewModel(_api, _navigate, _id));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"更新に失敗しました: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Back()
    {
        _navigate(new IssueDetailViewModel(_api, _navigate, _id));
    }
}
