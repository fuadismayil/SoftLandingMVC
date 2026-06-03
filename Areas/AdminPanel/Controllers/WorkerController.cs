using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using SoftLanding.Areas.AdminPanel.ViewModels;
using SoftLanding.Data;
using SoftLanding.Models;
using SoftLanding.Utilities.Extentions;
using System.Threading.Tasks;

namespace SoftLanding.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Roles = "Admin,Moderator")]

    public class WorkerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<GetWorkerVM> workerVMs = await _context.Workers.Where(w => !w.IsDeleted).Select(w => new GetWorkerVM
            {
                Id = w.Id,
                FullName = w.FullName,
                Profession = w.Profession,
                Description = w.Description,
                ImageUrl = w.ImageUrl
            }).ToListAsync();
            return View(workerVMs);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateWorkerVM createWorkerVM)
        {
            if (!ModelState.IsValid) return View(createWorkerVM);
            if (!createWorkerVM.Photo.CheckFileType("image/"))
            {
                ModelState.AddModelError(nameof(createWorkerVM.Photo), "File type is incorrect");
                return View(createWorkerVM);
            }
            if (!createWorkerVM.Photo.CheckFileSize(Utilities.Enums.FileSize.MB, 2))
            {
                ModelState.AddModelError(nameof(createWorkerVM.Photo), "File size is incorrect");
                return View(createWorkerVM);
            }

            Worker worker = new()
            {
                FullName = createWorkerVM.FullName,
                Profession = createWorkerVM.Profession,
                Description = createWorkerVM.Description,
                ImageUrl = await createWorkerVM.Photo.CreateFileAsync(_env.WebRootPath, "assets/images")
            };
            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            Worker? worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker is null) return NotFound();
            UpdateWorkerVM updateWorkerVM = new()
            {
                FullName = worker.FullName,
                Profession = worker.Profession,
                Description = worker.Description,
                ImageUrl = worker.ImageUrl
            };
            return View(updateWorkerVM);

        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateWorkerVM updateWorkerVM)
        {
            if (id is null) return BadRequest();
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker is null) return NotFound();
            if (!ModelState.IsValid) return View(updateWorkerVM);
            if (updateWorkerVM.Photo is not null)
            {
                if (!updateWorkerVM.Photo.CheckFileType("image/"))
                {
                    ModelState.AddModelError(nameof(updateWorkerVM.Photo), "File type is incorrect");
                    return View(updateWorkerVM);
                }
                if (!updateWorkerVM.Photo.CheckFileSize(Utilities.Enums.FileSize.MB, 2))
                {
                    ModelState.AddModelError(nameof(updateWorkerVM.Photo), "File size is incorrect");
                    return View(updateWorkerVM);
                }
                string fileName = await updateWorkerVM.Photo.CreateFileAsync(_env.WebRootPath, "assets/images");
                updateWorkerVM.ImageUrl.DeleteFile(_env.WebRootPath, "assets/images");
                worker.ImageUrl = fileName;
            }
            worker.FullName = updateWorkerVM.FullName;
            worker.Profession = updateWorkerVM.Profession;
            worker.Description = updateWorkerVM.Description;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker is null) return NotFound();
            DetailWorkerVM detailWorkerVM = new()
            {
                FullName = worker.FullName,
                Profession = worker.Profession,
                Description = worker.Description,
                ImageUrl = worker.ImageUrl
            };
            return View(detailWorkerVM);

        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);
            if (worker is null) return NotFound();

            worker.ImageUrl.DeleteFile(_env.WebRootPath, "assets/images");
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
