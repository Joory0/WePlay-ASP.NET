using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WePlay.Models;
using WePlay.Data;
using Microsoft.AspNetCore.Authorization; // Nouf: needed for [Authorize] 

public class MatchesController : Controller
{
    private readonly ApplicationDbContext _context;

    public MatchesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: MATCHS
    public async Task<IActionResult> Index() /* bring all matches and send it to view*/
    {
        return View(await _context.Match.ToListAsync());
    }
    // To display the search form
    public IActionResult SearchForm()
    {
        return View();
    }

    // To search for matches
    public async Task<IActionResult> SearchResults(string SearchPhrase)
    {
        return View("Index", await _context.Match
            .Where(m => m.Game.Contains(SearchPhrase)
                     || m.Team1.Contains(SearchPhrase)
                     || m.Team2.Contains(SearchPhrase))
            .ToListAsync());
    }

    // GET: MATCHS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var match = await _context.Match
            .FirstOrDefaultAsync(m => m.MatchId == id);
        if (match == null)
        {
            return NotFound();
        }

        return View(match);
    }

    // GET: MATCHS/Create
    [Authorize] // Nouf: only logged-in users can open Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MATCHS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize] // Nouf: only logged-in users can save a new match
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("MatchId,Date,Time,Game,Team1,Team2")] Match match)
    {
        if (ModelState.IsValid)
        {
            _context.Add(match);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(match);
    }

    // GET: MATCHS/Edit/5
    [Authorize] // Nouf: only logged-in users can open Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var match = await _context.Match.FindAsync(id);
        if (match == null)
        {
            return NotFound();
        }
        return View(match);
    }

    // POST: MATCHS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize] // Nouf: only logged-in users can save changes
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("MatchId,Date,Time,Game,Team1,Team2")] Match match)
    {
        if (id != match.MatchId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(match);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatchExists(match.MatchId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(match);
    }

    // GET: MATCHS/Delete/5
    [Authorize] // Nouf: only logged-in users can open Delete
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var match = await _context.Match
            .FirstOrDefaultAsync(m => m.MatchId == id);
        if (match == null)
        {
            return NotFound();
        }

        return View(match);
    }

    // POST: MATCHS/Delete/5
    [Authorize] // Nouf: only logged-in users can delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var match = await _context.Match.FindAsync(id);
        if (match != null)
        {
            _context.Match.Remove(match);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MatchExists(int? id)
    {
        return _context.Match.Any(e => e.MatchId == id);
    }
}