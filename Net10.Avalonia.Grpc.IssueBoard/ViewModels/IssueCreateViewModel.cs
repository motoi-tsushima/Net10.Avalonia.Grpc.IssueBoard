using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IssueBoard.Grpc;
using Net10.Avalonia.Grpc.IssueBoard.Services;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueCreateViewModel : ViewModelBase
{
    private readonly IssueApiService _api;
    private readonly Action<object> _navigate;

    [ObservableProperty] private string _authorName = string.Empty;
    [ObservableProperty] private string _category = string.Empty;
    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;

    public IssueCreateViewModel(IssueApiService api, Action<object> navigate)
    {
        _api = api;
        _navigate = navigate;
        AuthorName = LocalSettings.Get("AuthorName") ?? string.Empty;
    }

    [RelayCommand]
    private async Task ExecuteCreate()
    {
        ErrorMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(AuthorName)) { ErrorMessage = "記入者氏名は必須です。"; return; }
        if (AuthorName.Length > 50) { ErrorMessage = "記入者氏名は50文字以内で入力してください。"; return; }
        if (string.IsNullOrWhiteSpace(Title)) { ErrorMessage = "課題タイトルは必須です。"; return; }
        if (Title.Length > 100) { ErrorMessage = "課題タイトルは100文字以内で入力してください。"; return; }
        if (string.IsNullOrWhiteSpace(Description)) { ErrorMessage = "課題の文面は必須です。"; return; }
        if (Description.Length > 2000) { ErrorMessage = "課題の文面は2000文字以内で入力してください。"; return; }
        if (Category.Length > 30) { ErrorMessage = "カテゴリ名は30文字以内で入力してください。"; return; }

        try
        {
            var req = new CreateIssueRequest
            {
                AuthorName = AuthorName,
                Category = Category,
                Title = Title,
                Description = Description,
            };
            await _api.CreateIssueAsync(req);
            LocalSettings.Set("AuthorName", AuthorName);
            _navigate(new IssueListViewModel(_api, _navigate));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登録に失敗しました: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Back()
    {
        _navigate(new IssueListViewModel(_api, _navigate));
    }
}
