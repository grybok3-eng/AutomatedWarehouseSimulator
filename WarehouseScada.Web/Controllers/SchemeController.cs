using Microsoft.AspNetCore.Mvc;
using WarehouseScada.Web.Services;

namespace WarehouseScada.Web.Controllers;

public sealed class SchemeController : Controller
{
    private readonly LiveValueCache _cache;
    private readonly SchemeConfigService _scheme;

    public SchemeController(LiveValueCache cache, SchemeConfigService scheme)
    {
        _cache = cache;
        _scheme = scheme;
    }

    public IActionResult Index() => View(_scheme.GetSensors());

    [HttpGet]
    public IActionResult Current() => Json(_cache.GetAll());
}
