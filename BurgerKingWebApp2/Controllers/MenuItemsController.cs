
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BurgerKingWebApp2.Models;
using BurgerKingWebApp2.Data;
using Microsoft.AspNetCore.Authorization;
public class MenuItemsController : Controller
{
    private readonly ApplicationDbContext _context;

    public MenuItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: MENUITEMS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.MenuItem.ToListAsync());
    }

    // GET: MENUITEMS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var menuitem = await _context.MenuItem
            .FirstOrDefaultAsync(m => m.Id == id);
        if (menuitem == null)
        {
            return NotFound();
        }

        return View(menuitem);
    }

    // GET: MENUITEMS/Create
    [Authorize]
    public IActionResult Create()
    {
        return View();
    }

    // POST: MENUITEMS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name,Category,Price,Description")] MenuItems menuitem)
    {
        if (ModelState.IsValid)
        {
            _context.Add(menuitem);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(menuitem);
    }

    // GET: MENUITEMS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var menuitem = await _context.MenuItem.FindAsync(id);
        if (menuitem == null)
        {
            return NotFound();
        }
        return View(menuitem);
    }

    // POST: MENUITEMS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Name,Category,Price,Description")] MenuItems menuitem)
    {
        if (id != menuitem.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(menuitem);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MenuItemExists(menuitem.Id))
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
        return View(menuitem);
    }

    // GET: MENUITEMS/Delete/5
    [Authorize]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var menuitem = await _context.MenuItem
            .FirstOrDefaultAsync(m => m.Id == id);
        if (menuitem == null)
        {
            return NotFound();
        }

        return View(menuitem);
    }

    // POST: MENUITEMS/Delete/5
    [Authorize]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var menuitem = await _context.MenuItem.FindAsync(id);
        if (menuitem != null)
        {
            _context.MenuItem.Remove(menuitem);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MenuItemExists(int? id)
    {
        return _context.MenuItem.Any(e => e.Id == id); }



        public async Task<IActionResult> SearchForm()
    {
        return View();
    }
   
    public async Task<IActionResult> ShowSearchFormResult(String SearchItem)
    {
        return _context.MenuItem != null ?
                      View("Index", await _context.MenuItem.Where(j => j.Name.Contains(SearchItem)).ToListAsync()) :
                      Problem("Entity set 'ApplicationDbContext.MenuItem'  is null.");
    }

}

