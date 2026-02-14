using Microsoft.AspNetCore.Mvc;
using BagisYurdu.Models;

namespace BagisYurdu.Controllers;

public class GonulluController : Controller
{
    public IActionResult Index()
    {
        return View(new GonulluViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(GonulluViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Gerçek projede gönüllü kaydı veritabanına yazılır
        return RedirectToAction(nameof(Basarili));
    }

    public IActionResult Basarili()
    {
        return View();
    }
}
