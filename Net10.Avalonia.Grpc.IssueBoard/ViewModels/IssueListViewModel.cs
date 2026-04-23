using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IssueBoard.Grpc;
using Net10.Avalonia.Grpc.IssueBoard.Services;
using System.Collections.ObjectModel;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueListViewModel : ViewModelBase
{
    private readonly IssueApiService _api;
    private readonly Action<object> _navigate;

    [ObservableProperty]
    private ObservableCollection<IssueItemViewModel> _issues = [];

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _isLoading;

    public IssueListViewModel(IssueApiService api, Action<object> navigate)
    {
        _api = api;
        _navigate = navigate;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;
        try
        {
            var list = await _api.GetAllIssuesAsync();
            Issues = new ObservableCollection<IssueItemViewModel>(
                list.Select(dto => new IssueItemViewModel(dto)));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"データの読み込みに失敗しました: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SelectIssue(IssueItemViewModel item)
    {
        _navigate(new IssueDetailViewModel(_api, _navigate, item.Id));
    }

    [RelayCommand]
    private void CreateIssue()
    {
        _navigate(new IssueCreateViewModel(_api, _navigate));
    }

    [RelayCommand]
    private void Exit()
    {
        if (global::Avalonia.Application.Current?.ApplicationLifetime is
            global::Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
