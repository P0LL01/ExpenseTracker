using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ExpenseTracker.Models;
using ExpenseTracker.Data; // <--- 1. IMPORT THIS

namespace ExpenseTracker.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ExpenseDbContext _context; // <--- 2. ADD THIS FIELD

    // 3. UPDATE THE CONSTRUCTOR TO ACCEPT THE CONTEXT
    public HomeController(ILogger<HomeController> logger, ExpenseDbContext context)
    {
        _logger = logger;
        _context = context; // <--- ASSIGN IT HERE
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Expenses()
    {
        // var currentUserId = "TestUser1"; // Must match the ID above
        // var userExpenses = _context.Expenses
        //                            .Where(x => x.UserId == currentUserId)
        //                            .ToList();

        // var allExpenses = _context.Expenses.ToList();
        // return View(allExpenses);
        // //return View(userExpenses);

        // Ζητάμε ΟΛΑ τα έξοδα από τη βάση και τα μετατρέπουμε σε λίστα
    var allExpenses = _context.Expenses.ToList();
    
    // Στέλνουμε τη λίστα στο View
    return View(allExpenses);
    }

    // adds an action for the edit/create expense functionality 
    public IActionResult EditExpense()
    {
        return View(new Expense());
    }

    // submits the expense form 
    [HttpPost]
    public IActionResult EditExpenseForm(Expense model)
    {
        // checks the date
        if (model.Date == DateTime.MinValue) model.Date = DateTime.Now;

        // removes the userId
        ModelState.Remove("UserId");

        // This algorithm makes a userID temp value and then saves the expense
        // then, it makes another save function and changes the userID bracket 
        // in order to print out the correct ID nulber in the TestUserID bracket
        if (ModelState.IsValid)
        {
            if (model.Id == 0)
            {
               
                // makes the temp userID
                model.UserId = "Temp";

                // saves the expense registry in order to generate the id
                _context.Expenses.Add(model);
                _context.SaveChanges();

                // this step makes the correct testuserID
                model.UserId = "testUser" + model.Id;

                // updates and re-saves the expense registry to the database
                _context.Expenses.Update(model);
                _context.SaveChanges();
            }
            else
            {
                // this else statement checks if the id slready exists
                model.UserId = "testUser" + model.Id;
                _context.Expenses.Update(model);
                _context.SaveChanges();
            }

            return RedirectToAction("Expenses");
        }

        return View("EditExpense", model);
    }
    public IActionResult Goals()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}