using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NhanVienController : ControllerBase
    {
         private readonly AppDbContext _context;

        public NhanVienController(AppDbContext context)
        {
        _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<NhanVien>>> GetNhanViens()
        {
        return await _context.NhanViens.ToListAsync();
        }

    [   HttpGet("{id}")]
        public async Task<ActionResult<NhanVien>> GetNhanVien(Guid id)
        {
        var nhanVien = await _context.NhanViens.FindAsync(id);

        if (nhanVien == null)
        {
            return NotFound();
        }

        return nhanVien;
        }

        [HttpPost]
        public async Task<ActionResult<NhanVien>> CreateNhanVien(NhanVien nhanVien)
        {
        nhanVien.Id = Guid.NewGuid();
        _context.NhanViens.Add(nhanVien);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetNhanVien), new { id = nhanVien.Id }, nhanVien);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNhanVien(Guid id, NhanVien nhanVien)
        {
        if (id != nhanVien.Id)
        {
            return BadRequest();
        }

        _context.Entry(nhanVien).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!NhanVienExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNhanVien(Guid id)
        {
        var nhanVien = await _context.NhanViens.FindAsync(id);
        if (nhanVien == null)
        {
            return NotFound();
        }

        _context.NhanViens.Remove(nhanVien);
        await _context.SaveChangesAsync();

        return NoContent();
        }

        private bool NhanVienExists(Guid id)
        {
        return _context.NhanViens.Any(e => e.Id == id);
        }
}
}