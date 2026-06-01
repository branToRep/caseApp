namespace caseApp.ViewModels;

public class CaseViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public List<RequestViewModel> Requests { get; set; } = new();
}

public class RequestViewModel
{
    public int Id { get; set; }
    public string RequestType { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; }
    public string? LoggedBy { get; set; }
    public string Priority { get; set; } = string.Empty;
}