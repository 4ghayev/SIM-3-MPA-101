using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SIM_3_MPA_101.Contexts;
using SIM_3_MPA_101.Models;
using SIM_3_MPA_101.ViewModels.PositionViewModels;

namespace SIM_3_MPA_101.Areas.Admin.Controllers
{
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
            var positions = await _context.Positions.Select(x => new PositionGetVM()
            {
                Id = x.Id,
                Name = x.Name
            }).ToListAsync();
            return View(positions);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(PositionCreateVM vm)
        {

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExist = await _context.Positions.AnyAsync(x => x.Name == vm.Name);

            if (isExist)
            {
                ModelState.AddModelError("Name", "This Position Already exists");
                return View(vm);
            }

            Position position = new Position()
            {
                Name = vm.Name
            };
            await _context.AddAsync(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Update(int id)
        {
            var position = await _context.Positions.FindAsync(id);

            if (position is null)
            {
                return NotFound();
            }

            PositionUpdateVM vm = new PositionUpdateVM()
            {
                Id = position.Id,
                Name = position.Name
            };

            return View(vm);

        }

        [HttpPost]
        public async Task<IActionResult> Update(PositionUpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var existPosition = await _context.Positions.FindAsync(vm.Id);

            if (existPosition is null)
            {
                ModelState.AddModelError("Id", "Position Not Found");
                return View(vm);
            }
            existPosition.Name = vm.Name;
            _context.Positions.Update(existPosition);

            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var position = await _context.Positions.FirstOrDefaultAsync(x => x.Id == id);

            if (position is null)
            {
                return NotFound();
            }

            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }




    }
}
