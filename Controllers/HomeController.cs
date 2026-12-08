using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IRepository<Course> _courseRepository;

    public HomeController(ILogger<HomeController> logger, IRepository<Course> courseRepository)
    {
        _logger = logger;
        _courseRepository = courseRepository;
    }

    public async Task<IActionResult> Index(string? search)
    {
        var courses = await _courseRepository.GetAllAsync();
        var model = courses.Select(course => course.CourseName).ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            model = model
                .Where(name => name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        ViewData["Search"] = search;
        return View(model);
    }

    public async Task<IActionResult> Privacy()
    {
        await Task.CompletedTask;
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error()
    {
        await Task.CompletedTask;
        return View();
    }
}
