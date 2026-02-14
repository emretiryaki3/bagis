using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BagisYurdu.Models;

namespace BagisYurdu.Controllers;

public class BagisController : Controller
{
    public IActionResult Index()
    {
        return View(new BagisViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(BagisViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Gerçek projede burada ödeme/veritabanı entegrasyonu yapılır
        return RedirectToAction(nameof(Basarili));
    }

    public IActionResult Basarili()
    {
        return View();
    }
}
