using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sim3.Context;
using Sim3.Helper;
using Sim3.Models;
using Sim3.ViewModels.Architect;

namespace Sim3.Areas.Admin.Controllers;
[Area("Admin")]

public class ArchitectController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _folderPath;

    public ArchitectController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
        _folderPath=Path.Combine(_env.WebRootPath,"images");
    }

    public async Task<IActionResult> Index()
    {
        var architects = await _context.Architects.Include(x=>x.Position).Select(a => new ArchitectGetVM()
        {
            Id = a.Id,
            FullName = a.FullName,
            Description = a.Description,
            PositionName = a.Position.Name,
            SocialMedia = a.SocialMedia,
            Image = a.Image
        }).ToListAsync();
        return View(architects);
    }

    public async Task<IActionResult> Create()
    {
        await _sendPositionWithViewBag();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(ArchitectCreateVM vm)
    {
        await _sendPositionWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);

        var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
        if (!isExistPosition)
        {
            ModelState.AddModelError("PositionId", "This position is not found");
            return View(vm);
        }

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Seklin olcusu 2mb-dan cox ola bilmez.");
            return View(vm);
        }
        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "Yalniz image tipli sekil yukleyin");
            return View(vm);
        }

        string uniqueFileName = await vm.Image.FileUpload(_folderPath);

        Architect architect = new()
        {
            FullName = vm.FullName,
            Description = vm.Description,
            PositionId = vm.PositionId,
            SocialMedia = vm.SocialMedia,
            Image = uniqueFileName
        };

        await _context.Architects.AddAsync(architect);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
        
    }


    public async Task<IActionResult> Delete(int id)
    {
        var architect = await _context.Architects.FindAsync(id);
        if (architect is null)
            return NotFound();

        _context.Architects.Remove(architect);
        await _context.SaveChangesAsync();

        string deletedImagePath = Path.Combine(_folderPath, architect.Image);
        ExtensionMethods.DeleteFile(deletedImagePath);
        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult>Update(int id)
    {
        var architect = await _context.Architects.FindAsync(id);
        if (architect is null)
            return NotFound();

        ArchitectUpdateVM vm = new()
        {
            FullName = architect.FullName,
            Description = architect.Description,
            SocialMedia = architect.SocialMedia,
            PositionId = architect.PositionId
        };
        await _sendPositionWithViewBag();
        return View(vm);
    }


    [HttpPost]
    public async Task<IActionResult>Update(ArchitectUpdateVM vm)
    {
        await _sendPositionWithViewBag();
        if (!ModelState.IsValid)
            return View(vm);
        var isExistPosition = await _context.Positions.AnyAsync(a => a.Id == vm.PositionId);
        if (!isExistPosition)
        {
            ModelState.AddModelError("PositionId", "This position is not found ");
            return View(vm);
        }

        if (!vm.Image.CheckSize(2))
        {
            ModelState.AddModelError("Image", "Seklin olcusu 2mb-dan cox olmamalidir");
            return View(vm);
        }

        if (!vm.Image.CheckType("image"))
        {
            ModelState.AddModelError("Image", "Image tipli sekil yukleyin");
            return View(vm);
        }

        var isExistArchitect = await _context.Architects.FindAsync(vm.Id);
        if (isExistArchitect is null)
            return BadRequest();

        isExistArchitect.FullName = vm.FullName;
        isExistArchitect.Description = vm.Description;
        isExistArchitect.SocialMedia = vm.SocialMedia;
        isExistArchitect.PositionId = vm.PositionId;

        if(vm.Image is { })
        {
            string newImagePath = await vm.Image.FileUpload(_folderPath);
            string oldImage = Path.Combine(_folderPath, isExistArchitect.Image);
            ExtensionMethods.DeleteFile(oldImage);
            isExistArchitect.Image = newImagePath;
        }

        _context.Architects.Update(isExistArchitect);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task _sendPositionWithViewBag()
    {
        var positions = await _context.Positions.Select(p => new SelectListItem()
        {
            Value = p.Id.ToString(),
            Text=p.Name           
        }).ToListAsync();

        ViewBag.Positions = positions;
    }
}
