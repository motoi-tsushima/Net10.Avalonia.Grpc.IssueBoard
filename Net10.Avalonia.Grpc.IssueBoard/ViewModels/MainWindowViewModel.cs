using CommunityToolkit.Mvvm.ComponentModel;
using Net10.Avalonia.Grpc.IssueBoard.Services;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private object _currentViewModel;

        private readonly IssueApiService _api;

        public MainWindowViewModel()
        {
            _api = new IssueApiService("https://localhost:7297");
            var listVm = new IssueListViewModel(_api, Navigate);
            _currentViewModel = listVm;
            _ = listVm.LoadAsync();
        }

        private async void Navigate(object vm)
        {
            CurrentViewModel = vm;
            if (vm is IssueListViewModel listVm)
                await listVm.LoadAsync();
            else if (vm is IssueDetailViewModel detailVm)
                await detailVm.LoadAsync();
            else if (vm is IssueEditViewModel editVm)
                await editVm.LoadAsync();
            else if (vm is IssueDeleteViewModel deleteVm)
                await deleteVm.LoadAsync();
        }
    }
}

