using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BugTrackerApi.Data;
using BugTrackerApi.Models;

namespace BugTrackerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BugsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BugsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var bugs = await _context.Bugs.ToListAsync();
            return Ok(bugs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug == null)
                return NotFound();

            return Ok(bug);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Bug bug)
        {
            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();
            return Ok(bug);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Bug bug)
        {
            var existing = await _context.Bugs.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Title = bug.Title;
            existing.Description = bug.Description;
            existing.Status = bug.Status;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug == null)
                return NotFound();

            _context.Bugs.Remove(bug);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
