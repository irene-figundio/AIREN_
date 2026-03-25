using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using airen.core.Models;
using airen.infrastructure.Data;

namespace airen.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostHistoriesController : ControllerBase
    {
        private readonly AirenDbContext _context;

        public PostHistoriesController(AirenDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post_history>>> GetPost_Histories()
        {
            return await _context.Post_Histories.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Post_history>> GetPost_history(int id)
        {
            var post_history = await _context.Post_Histories.FindAsync(id);

            if (post_history == null)
            {
                return NotFound();
            }

            return post_history;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutPost_history(int id, Post_history post_history)
        {
            if (id != post_history.post_id)
            {
                return BadRequest();
            }

            _context.Entry(post_history).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Post_historyExists(id))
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

        [HttpPost]
        public async Task<ActionResult<Post_history>> PostPost_history(Post_history post_history)
        {
            _context.Post_Histories.Add(post_history);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPost_history", new { id = post_history.post_id }, post_history);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost_history(int id)
        {
            var post_history = await _context.Post_Histories.FindAsync(id);
            if (post_history == null)
            {
                return NotFound();
            }

            _context.Post_Histories.Remove(post_history);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Post_historyExists(int id)
        {
            return _context.Post_Histories.Any(e => e.post_id == id);
        }
    }
}