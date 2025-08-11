using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using TriviaQuiz.Data;
using TriviaQuiz.Models;

namespace TriviaQuiz.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View();
    }
    public IActionResult Math()
    {
        return View();
    }
    public IActionResult English()
    {
        return View();
    }
    
    public IActionResult General(int id = 1)
    {
        var objQuizList = _db.General.FirstOrDefault(g => g.Id == id);
        if(objQuizList == null)
        {
            return NotFound();
        }

        var nextQuestion = _db.General.Where(g => g.Id > id)
                                      .OrderBy(g => g.Id)
                                      .FirstOrDefault();
        
        ViewBag.NextId = nextQuestion?.Id;

        var previousQuestion = _db.General.Where(g => g.Id < id)
                                          .OrderByDescending(g => g.Id)
                                          .FirstOrDefault();

        ViewBag.PreviousId = previousQuestion?.Id;

        return View(objQuizList);
    }
    [HttpPost]
    public IActionResult Submit(Quiz obj, int id)
    {
        var addAnswer = _db.General.Find(id);
        if(addAnswer != null)
        {
            _db.General.Add(obj);
            _db.SaveChanges();
        }                       
        return RedirectToAction("Index");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
