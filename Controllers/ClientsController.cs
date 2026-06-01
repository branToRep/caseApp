using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using caseApp.Data;
using caseApp.Models;
using caseApp.ViewModels;

namespace caseApp.Controllers;

public class ClientsController : Controller
{
    private readonly ApplicationDbContext _context;
    
    public ClientsController(ApplicationDbContext context)
    {
        _context = context;
    }
    
    public async Task<IActionResult> Index()
    {
        var clients = await _context.Clients
            .Include(c => c.Cases)
            .ThenInclude(cs => cs.Requests)
            .ToListAsync();
        return View(clients);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken] 
    public async Task<IActionResult> Create([FromBody] Client client)
    {
        if (ModelState.IsValid)
        {
            client.CreatedAt = DateTime.UtcNow;
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();
            return Json(client);
        }
        return BadRequest();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCase([FromBody] Case newCase)
    {
        if (newCase == null)
        {
            return BadRequest("Case is null");
        }
        
        if (string.IsNullOrWhiteSpace(newCase.Title))
        {
            return BadRequest("Case title is required");
        }
        
        newCase.StartDate = DateTime.UtcNow;
        newCase.Status = "Open";
        
        _context.Cases.Add(newCase);
        await _context.SaveChangesAsync();
        
        return Ok(newCase);
    }    
    
    public async Task<IActionResult> GetCases(int clientId)
    {
        var cases = await _context.Cases
            .Include(c => c.Requests)
            .Where(c => c.ClientId == clientId)
            .OrderByDescending(c => c.StartDate)
            .Select(c => new CaseViewModel
            {
                Id = c.Id,
                Title = c.Title,
                Description = c.Description,
                Status = c.Status,
                Priority = c.Priority,
                StartDate = c.StartDate,
                Requests = c.Requests.Select(r => new RequestViewModel
                {
                    Id = r.Id,
                    RequestType = r.RequestType,
                    Details = r.Details,
                    LoggedAt = r.LoggedAt,
                    LoggedBy = r.LoggedBy,
                    Priority = r.Priority
                }).ToList()
            })
            .ToListAsync();
        
        return Json(cases);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRequest([FromBody] Request request)
    {
        if (request == null)
        {
            return BadRequest("Request is null");
        }
        
        request.LoggedAt = DateTime.UtcNow;
        _context.Requests.Add(request);
        await _context.SaveChangesAsync();
        
        return Ok(request);
    }

    // Get all requests for a specific case
    [HttpGet]
    public async Task<IActionResult> GetRequests(int caseId)
    {
        var requests = await _context.Requests
            .Where(r => r.CaseId == caseId)
            .OrderByDescending(r => r.LoggedAt)
            .Select(r => new
            {
                r.Id,
                r.RequestType,
                r.Details,
                r.LoggedAt,
                r.LoggedBy,
                r.Priority
            })
            .ToListAsync();
        
        return Json(requests);
    }

    // Get detailed information for a single request
    [HttpGet]
    public async Task<IActionResult> GetRequestDetails(int requestId)
    {
        var request = await _context.Requests
            .Where(r => r.Id == requestId)
            .Select(r => new
            {
                r.Id,
                r.RequestType,
                r.Details,
                r.LoggedAt,
                r.LoggedBy,
                r.Priority
            })
            .FirstOrDefaultAsync();
        
        if (request == null)
        {
            return NotFound("Request not found");
        }
        
        return Json(request);
    }    
}