using System.Security.Claims;
using Alumni.Business.DTOs.JobPosting;
using Alumni.DataAccess.Context;
using Alumni.Domain.Entities;
using Alumni.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni.API.Controllers;

[Route("job-postings")]
[ApiExplorerSettings(IgnoreApi = true)]
public class JobPostingsViewController : Controller
{
    private readonly AlumniDbContext _db;
    private readonly IUserRepository _userRepository;

    public JobPostingsViewController(AlumniDbContext db, IUserRepository userRepository)
    {
        _db = db;
        _userRepository = userRepository;
    }

    /// <summary>İş ilanları listesi UI görünümü.</summary>
    [HttpGet("")]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var postings = await _db.JobPostings
            .Include(j => j.Company)
            .Include(j => j.Applications)
            .OrderByDescending(j => j.CreatedAt)
            .ToListAsync();
        ViewBag.Companies = await _db.Companies.ToListAsync();
        return View("~/Views/JobPostings/Index.cshtml", postings);
    }

    /// <summary>Yeni ilan oluşturma sayfası. (Admin, Academician)</summary>
    [HttpGet("create")]
    [Authorize(Roles = "Admin,Academician")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Companies = await _db.Companies.ToListAsync();
        return View("~/Views/JobPostings/Create.cshtml", new CreateJobPostingRequest());
    }

    /// <summary>Yeni ilanı kaydeder. (Admin, Academician)</summary>
    [HttpPost("create")]
    [HttpPost("")]
    [Authorize(Roles = "Admin,Academician")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] CreateJobPostingRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            TempData["ErrorMessage"] = "İlan başlığı (title) zorunludur.";
            ViewBag.Companies = await _db.Companies.ToListAsync();
            return View("~/Views/JobPostings/Create.cshtml", request);
        }

        if (request.Title.Trim().Length > 120)
        {
            TempData["ErrorMessage"] = "İlan başlığı (title) en fazla 120 karakter olabilir.";
            ViewBag.Companies = await _db.Companies.ToListAsync();
            return View("~/Views/JobPostings/Create.cshtml", request);
        }

        if (request.CompanyId <= 0)
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir şirket seçiniz.";
            ViewBag.Companies = await _db.Companies.ToListAsync();
            return View("~/Views/JobPostings/Create.cshtml", request);
        }

        var company = await _db.Companies.FindAsync(request.CompanyId);
        if (company == null)
        {
            TempData["ErrorMessage"] = "Lütfen geçerli bir şirket seçiniz.";
            ViewBag.Companies = await _db.Companies.ToListAsync();
            return View("~/Views/JobPostings/Create.cshtml", request);
        }

        var chosenLocation = !string.IsNullOrWhiteSpace(request.City)
            ? request.City.Trim()
            : (!string.IsNullOrWhiteSpace(request.Location) ? request.Location.Trim() : null);

        var posting = new JobPosting
        {
            CompanyId = request.CompanyId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Requirements = request.Requirements?.Trim(),
            Location = chosenLocation,
            EmploymentType = !string.IsNullOrWhiteSpace(request.EmploymentType) ? request.EmploymentType.Trim() : "Tam Zamanlı",
            SalaryRange = request.SalaryRange?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            ClosingDate = request.ClosingDate
        };

        _db.JobPostings.Add(posting);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"'{posting.Title}' ilanı başarıyla yayımlandı.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>İlan detay sayfası.</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var posting = await _db.JobPostings
            .Include(j => j.Company)
            .Include(j => j.Applications)
            .FirstOrDefaultAsync(j => j.Id == id);
        if (posting == null)
        {
            TempData["ErrorMessage"] = "İlan bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View("~/Views/JobPostings/Details.cshtml", posting);
    }

    /// <summary>İlana başvuru yapma formu. (Giriş gerekli)</summary>
    [HttpGet("{id:int}/apply")]
    [Authorize]
    public async Task<IActionResult> Apply(int id)
    {
        var posting = await _db.JobPostings.Include(j => j.Company).FirstOrDefaultAsync(j => j.Id == id);
        if (posting == null)
        {
            TempData["ErrorMessage"] = "İlan bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CurrentUserName = User.Identity?.Name ?? string.Empty;
        ViewBag.CurrentUserEmail = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        return View("~/Views/JobPostings/Apply.cshtml", posting);
    }

    /// <summary>Başvuru işlemini giriş yapmış kullanıcının kimliği (claims) üzerinden kaydeder.</summary>
    [HttpPost("{id:int}/apply")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitApplication(
        int id,
        [FromForm] string? applicantName,
        [FromForm] string? applicantEmail,
        [FromForm] string? coverLetter,
        [FromForm] string? resumeUrl)
    {
        var posting = await _db.JobPostings.FindAsync(id);
        if (posting == null)
            return NotFound();

        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var currentUserId))
            return RedirectToAction("Login", "Account", new { returnUrl = $"/job-postings/{id}/apply" });

        var currentUser = await _userRepository.GetByIdAsync(currentUserId);
        if (currentUser == null || !currentUser.IsActive)
            return RedirectToAction("Login", "Account");

        var fullName = !string.IsNullOrWhiteSpace(applicantName)
            ? applicantName.Trim()
            : $"{currentUser.FirstName} {currentUser.LastName}";

        var email = !string.IsNullOrWhiteSpace(applicantEmail)
            ? applicantEmail.Trim()
            : currentUser.Email;

        var app = new JobApplication
        {
            JobPostingId = id,
            UserId = currentUser.Id, // Formdan değil, giriş yapan kullanıcının claims bilgisinden alınır
            ApplicantName = fullName,
            ApplicantEmail = email,
            CoverLetter = coverLetter?.Trim(),
            ResumeUrl = resumeUrl?.Trim(),
            Status = "Beklemede",
            AppliedAt = DateTime.UtcNow
        };

        _db.JobApplications.Add(app);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"'{posting.Title}' pozisyonuna başvurunuz alındı.";
        return Redirect("/applications");
    }
}
