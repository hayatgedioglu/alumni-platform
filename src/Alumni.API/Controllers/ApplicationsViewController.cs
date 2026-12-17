using System.Security.Claims;
using Alumni.DataAccess.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni.API.Controllers;

[Route("applications")]
[Authorize]
[ApiExplorerSettings(IgnoreApi = true)]
public class ApplicationsViewController : Controller
{
    private readonly AlumniDbContext _db;

    public ApplicationsViewController(AlumniDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Başvurular listesi görünümü.
    /// - Alumni: yalnızca kendi başvurularını ("Başvurularım") görür.
    /// - Admin / Academician: tüm başvuruları görür.
    /// </summary>
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var isPrivileged = User.IsInRole("Admin") || User.IsInRole("Academician");
        var query = _db.JobApplications
            .Include(a => a.JobPosting).ThenInclude(jp => jp.Company)
            .AsQueryable();

        if (!isPrivileged)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var currentUserId))
                return RedirectToAction("Login", "Account", new { returnUrl = "/applications" });

            query = query.Where(a => a.UserId == currentUserId);
            ViewBag.IsPersonalView = true;
        }
        else
        {
            ViewBag.IsPersonalView = false;
        }

        var applications = await query
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync();

        return View("~/Views/Applications/Index.cshtml", applications);
    }
}
