using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseScada.Web.Services;

namespace WarehouseScada.Web.Controllers;

[Authorize(Policy = "CanConfigure")]
public sealed class SettingsController : Controller
{
    private readonly SchemeConfigService _scheme;

    public SettingsController(SchemeConfigService scheme)
    {
        _scheme = scheme;
    }

    public IActionResult Index() => View(_scheme.GetSensors());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateMax(string topic, double max)
    {
        if (max < -50 || max > 2000)
        {
            TempData["Message"] = "Threshold must be between -50 and 2000.";
            return RedirectToAction("Index");
        }
        _scheme.UpdateMax(topic, max);
        TempData["Message"] = "Threshold saved by " + User.Identity?.Name;
        return RedirectToAction("Index");
    }
}
