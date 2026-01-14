using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sim3.Context;
using Sim3.Models;
using Sim3.ViewModels.Position;

namespace Sim3.Areas.Admin.Controllers;
[Area("Admin")]
public class PositionController : Controller
{
    private readonly AppDbContext _context;

    public PositionController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var positions = await _context.Positions.Select(p => new PositionGetVM()
        {
            Id = p.Id,
            Name = p.Name
        }).ToListAsync();
        return View(positions);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult>Create(PositionCreateVM vm)
    {
        if(!ModelState.IsValid)
        {
            return View(vm);
        }
        Position position = new()
        {
            Name = vm.Name
        };
        await _context.Positions.AddAsync(position);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult>Delete(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if(position is null)
            return NotFound();

         _context.Positions.Remove(position);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var position = await _context.Positions.FindAsync(id);
        if (position is null)
            return NotFound();
        PositionUpdateVM vm = new()
        {
            Name = position.Name
        };
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult>Update(PositionUpdateVM vm)
    {
        if (!ModelState.IsValid)
            return View(vm);
        var position = await _context.Positions.FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (position is null)
            return NotFound();

        position.Name = vm.Name;

        _context.Positions.Update(position);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
