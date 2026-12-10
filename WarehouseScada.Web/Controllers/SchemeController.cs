using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseScada.Web.Data;
using WarehouseScada.Web.Services;

namespace WarehouseScada.Web.Controllers;

[Authorize]
public sealed class SchemeController : Controller
{
    private readonly LiveValueCache _cache;
    private readonly ActuatorStateCache _actuatorCache;
    private readonly SchemeConfigService _scheme;
    private readonly ApplicationDbContext _db;

    public SchemeController(
        LiveValueCache cache,
        ActuatorStateCache actuatorCache,
        SchemeConfigService scheme,
        ApplicationDbContext db)
    {
        _cache = cache;
        _actuatorCache = actuatorCache;
        _scheme = scheme;
        _db = db;
    }

    public IActionResult Index()
    {
        ViewBag.Actuators = _scheme.GetActuators();
        return View(_scheme.GetSensors());
    }

    [HttpGet]
    public IActionResult Current() => Json(_cache.GetAll());

    [HttpGet]
    public IActionResult Actuators() => Json(_actuatorCache.GetAll());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "CanSaveReadings")]
    public async Task<IActionResult> Save()
    {
        string userName = User.Identity?.Name ?? "unknown";
        foreach (var r in _cache.GetAll())
        {
            _db.SensorSamples.Add(new SensorSample
            {
                Topic = r.Topic,
                Value = r.Value,
                Unit = r.Unit,
                MeasuredAtUtc = r.MeasuredAtUtc,
                SavedBy = userName
            });
        }
        await _db.SaveChangesAsync();
        return RedirectToAction("History");
    }

    public async Task<IActionResult> History()
    {
        var samples = await _db.SensorSamples
            .OrderByDescending(s => s.Id)
            .Take(50)
            .ToListAsync();
        return View(samples);
    }
}
