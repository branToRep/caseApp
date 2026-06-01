using System.ComponentModel.DataAnnotations;
namespace caseApp.Models;

public class Case
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string? Description { get; set; }
    
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    
    public string Status { get; set; } = "Open";
    public string Priority { get; set; } = "Medium";
    
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    
    public ICollection<Request> Requests { get; set; } = new List<Request>();
}