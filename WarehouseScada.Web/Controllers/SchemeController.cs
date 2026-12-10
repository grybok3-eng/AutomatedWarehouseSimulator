using Microsoft.AspNetCore.Mvc;
using WarehouseScada.Web.Data;
using WarehouseScada.Web.Services;

namespace WarehouseScada.Web.Controllers;

public sealed class SchemeController : Controller
{
    private readonly LiveValueCache _cache;
    private readonly SchemeConfigService _scheme;
    private readonly ApplicationDbContext _db;

    public SchemeController(LiveValueCache cache, SchemeConfigService scheme, ApplicationDbContext db)
    {
        _cache = cache;
        _scheme = scheme;
        _db = db;
    }

    public IActionResult Index() => View(_scheme.GetSensors());

    [HttpGet]
    public IActionResult Current() => Json(_cache.GetAll());

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public IActionResult Save()
    {
        foreach (var r in _cache.GetAll())
        {
            _db.SensorSamples.Add(new SensorSample
            {
                Topic = r.Topic,
                Value = r.Value,
                Unit = r.Unit,
                MeasuredAtUtc = r.MeasuredAtUtc
            });
        }
        _db.SaveChanges();
        return RedirectToAction("History");
    }

    public IActionResult History()
    {
        var samples = _db.SensorSamples
            .OrderByDescending(s => s.Id)
            .Take(50)
            .ToList();
        return View(samples);
    }
}
