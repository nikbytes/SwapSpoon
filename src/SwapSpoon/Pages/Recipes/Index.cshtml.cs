using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SwapSpoon.Data;
using SwapSpoon.Models;

namespace SwapSpoon.Pages.Recipes;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Recipe> Recipes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Recipes = await _db.Recipes
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}