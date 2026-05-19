using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using quanlysinhvien.data;
using quanlysinhvien.Models;

namespace quanlysinhvien.Controllers
{
    public class SinhViensController : Controller
    {
        private readonly UngDungDbContext _context;

        public SinhViensController(UngDungDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string tuKhoa)
        {
            var danhSach = from sv in _context.SinhViens
                           select sv;

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                danhSach = danhSach.Where(sv =>
                    sv.HoTen.Contains(tuKhoa) ||
                    sv.Email.Contains(tuKhoa) ||
                    sv.Lop.Contains(tuKhoa));
            }

            return View(await danhSach.ToListAsync());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SinhVien sinhVien)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sinhVien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sinhVien);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien == null)
            {
                return NotFound();
            }
            return View(sinhVien);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, SinhVien sinhVien)
        {
            if (id != sinhVien.MaSinhVien)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(sinhVien);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(sinhVien);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien == null)
            {
                return NotFound();
            }
            return View(sinhVien);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien != null)
            {
                _context.SinhViens.Remove(sinhVien);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien == null)
            {
                return NotFound();
            }

            return View(sinhVien);
        }
    }
}