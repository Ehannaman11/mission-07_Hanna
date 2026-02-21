using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HiltonFilmCollection.Data;
using HiltonFilmCollection.Models;

namespace HiltonFilmCollection.Controllers;

public class MoviesController : Controller
{
    private readonly AppDbContext _context;

    public MoviesController(AppDbContext context)
    {
        _context = context;
    }

    // ---------------------------------------------------------------
    // INDEX — display the full movie list and the Add Movie form
    // ---------------------------------------------------------------
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToListAsync();

        // Populate the category dropdown used by the Add Movie form
        ViewBag.Categories = new SelectList(
            await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(),
            "CategoryId", "CategoryName");

        return View(movies);
    }

    // ---------------------------------------------------------------
    // CREATE (POST) — add a new movie after validating required fields
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        if (!ModelState.IsValid)
        {
            // Collect all validation errors and surface them as a single alert
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage);

            TempData["CreateError"] = string.Join(" | ", errors);
            return RedirectToAction(nameof(Index));
        }

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // EDIT (GET) — load the movie and display the pre-filled edit form
    // ---------------------------------------------------------------
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
        {
            return NotFound();
        }

        // Provide the category list so the dropdown can pre-select the current value
        ViewBag.Categories = new SelectList(
            await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(),
            "CategoryId", "CategoryName",
            movie.CategoryId);   // third arg pre-selects the current category

        return View(movie);
    }

    // ---------------------------------------------------------------
    // EDIT (POST) — validate and save changes to an existing movie
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        // Ensure the route id matches the posted model id
        if (id != movie.MovieId)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            // Re-populate category dropdown before returning to the edit view
            ViewBag.Categories = new SelectList(
                await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(),
                "CategoryId", "CategoryName",
                movie.CategoryId);

            return View(movie);
        }

        try
        {
            _context.Update(movie);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // If the record no longer exists, treat it as NotFound
            if (!await _context.Movies.AnyAsync(m => m.MovieId == id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // ---------------------------------------------------------------
    // DELETE (POST) — remove a movie by id
    // ---------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}
