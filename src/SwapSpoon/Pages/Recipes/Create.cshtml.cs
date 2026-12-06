using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SwapSpoon.Data;
using SwapSpoon.Models;

namespace SwapSpoon.Pages.Recipes;

public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public Recipe Recipe { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        _db.Recipes.Add(Recipe);
        await _db.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}