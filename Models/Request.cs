namespace caseApp.Models;

public class Request
{
    public int Id { get; set; }
    
    public string RequestType { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    public string? LoggedBy { get; set; }
    public string Priority { get; set; } = "Medium";
    
    public int CaseId { get; set; }
    public Case? Case { get; set; }
}