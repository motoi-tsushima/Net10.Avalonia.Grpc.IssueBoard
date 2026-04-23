using CommunityToolkit.Mvvm.ComponentModel;
using IssueBoard.Grpc;

namespace Net10.Avalonia.Grpc.IssueBoard.ViewModels;

public partial class IssueItemViewModel : ObservableObject
{
    public int Id { get; }
    public string AuthorName { get; }
    public string CreatedAt { get; }
    public string Category { get; }
    public string Title { get; }
    public string StatusText { get; }
    public string ResolverName { get; }
    public string ResolvedAt { get; }

    public IssueItemViewModel(IssueDto dto)
    {
        Id = dto.Id;
        AuthorName = dto.AuthorName;
        CreatedAt = TryFormatDate(dto.CreatedAt, "yyyy/MM/dd HH:mm");
        Category = dto.Category;
        Title = dto.Title;
        StatusText = GetStatusText(dto.Status);
        ResolverName = dto.ResolverName;
        ResolvedAt = TryFormatDate(dto.ResolvedAt, "yyyy/MM/dd HH:mm");
    }

    private static string TryFormatDate(string iso, string format)
    {
        if (string.IsNullOrEmpty(iso)) return string.Empty;
        return DateTime.TryParse(iso, out var dt) ? dt.ToString(format) : iso;
    }

    public static string GetStatusText(int status) => status switch
    {
        0 => "未着手",
        1 => "着手中",
        2 => "解決失敗",
        3 => "課題確認不能",
        4 => "解決済み",
        _ => "不明"
    };
}
