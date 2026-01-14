using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIM_3_MPA_101.Contexts;
using SIM_3_MPA_101.Models;
using SIM_3_MPA_101.ViewModels;

namespace SIM_3_MPA_101.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ArchitectController : Controller
    {
        private readonly AppDbContext _context;

        public ArchitectController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            
            var architects =await _context.Architects
                .Include(x => x.Position)
                .Select(x => new ArchitectGetVM()
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Description = x.Description,
                    ImagePath = x.ImagePath,
                    PositionName = x.Position.Name
                }).ToListAsync();
            return View(architects);
        }

        public async Task<IActionResult> Create()
        {
            await _sendPositionWithViewBag();

            ArchitectCreateVM vm = new() { };
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Create(ArchitectCreateVM vm)
        {
            await _sendPositionWithViewBag();
            if (!ModelState.IsValid)
            {
                return View();
            }
            var isExistPosition = await _context.Positions.AnyAsync(x => x.Id == vm.PositionId);
            if (!isExistPosition)
            {
                ModelState.AddModelError("PositionId", "Position not found");
                return View(vm);
            }

            Architect architect = new()
            {
                FullName = vm.FullName,
                Description = vm.Description,
                ImagePath = vm.ImagePath,
                PositionId = vm.PositionId
            };

            await _context.Architects.AddAsync(architect);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int id)
        {
            var architect = await _context.Architects.FindAsync(id);
            if (architect is null)
            {
                return NotFound();
            }
            ArchitectUpdateVM vm = new()
            {
                Id=architect.Id,
                FullName=architect.FullName,
                Description=architect.Description,
                ImagePath=architect.ImagePath,
                PositionId=architect.PositionId
            };

            await _sendPositionWithViewBag();

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ArchitectUpdateVM vm)
        {
            await _sendPositionWithViewBag();
             if (!ModelState.IsValid)
            {
                return View(vm);
            }
            var isExistPosition = await _context.Positions.AnyAsync(x=>x.Id==vm.PositionId);

            if (isExistPosition)
            {
                ModelState.AddModelError("PositionId", "This position is not found");
                return View(vm);
            }

            var architect = await _context.Architects.FindAsync(vm.Id);
            if (architect is null)
            {
                return NotFound();
            }

            architect.PositionId = vm.PositionId;
            architect.FullName = vm.FullName;
            architect.ImagePath = vm.ImagePath;
            architect.Description = vm.Description;

            _context.Architects.Update(architect);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var architect = await _context.Architects.FindAsync(id);

            if (architect is null)
            {
                return NotFound();
            }

            _context.Architects.Remove(architect);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
            
        }

        private async Task _sendPositionWithViewBag()
        {
            var departments = await _context.Positions
                .Select(d => new SelectListItem()
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToListAsync();

            ViewBag.Departments = departments;
        }
    }
}
