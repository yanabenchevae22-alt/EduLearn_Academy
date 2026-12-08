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

    public async Task<IActionResult> Index()
    {
        var courses = await _courseRepository.GetAllAsync();
        var model = courses.Select(course => course.CourseName).ToList();
        return View(model);
    }

    public async Task<IActionResult> Privacy()
    {
        await Task.CompletedTask;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> BmrTdee(string Workout, string Weight, string Height, string Age)
    {
        await Task.CompletedTask;

        if (!WorkoutAccess.IsPremium(Workout))
        {
            TempData["Error"] = "Тренировката трябва да е премиум.";
            return RedirectToAction("Index");
        }

        if (!double.TryParse(Weight, out double weight) || weight <= 0 ||
            !double.TryParse(Height, out double height) || height <= 0 ||
            !int.TryParse(Age, out int age) || age <= 0)
        {
            TempData["Error"] = "Моля, въведете валидни положителни числа за вес, височина и възраст.";
            return RedirectToAction("Index");
        }

        if (!BmrTdeeService.TryCalculateBmrTdee(weight, height, age, out double bmr, out double tdee))
        {
            TempData["Error"] = "Невалидни входни данни за изчисляване на BMR/TDEE.";
            return RedirectToAction("Index");
        }

        TempData["Bmr"] = bmr.ToString();
        TempData["Tdee"] = tdee.ToString();
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error()
    {
        await Task.CompletedTask;
        return View();
    }
}
