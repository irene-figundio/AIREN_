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
    public class StorySeedsController : ControllerBase
    {
        private readonly AirenDbContext _context;

        public StorySeedsController(AirenDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Story_seeds>>> GetStory_Seeds()
        {
            return await _context.Story_Seeds.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Story_seeds>> GetStory_seeds(int id)
        {
            var story_seeds = await _context.Story_Seeds.FindAsync(id);

            if (story_seeds == null)
            {
                return NotFound();
            }

            return story_seeds;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutStory_seeds(int id, Story_seeds story_seeds)
        {
            if (id != story_seeds.seed_id)
            {
                return BadRequest();
            }

            _context.Entry(story_seeds).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Story_seedsExists(id))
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
        public async Task<ActionResult<Story_seeds>> PostStory_seeds(Story_seeds story_seeds)
        {
            _context.Story_Seeds.Add(story_seeds);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStory_seeds", new { id = story_seeds.seed_id }, story_seeds);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStory_seeds(int id)
        {
            var story_seeds = await _context.Story_Seeds.FindAsync(id);
            if (story_seeds == null)
            {
                return NotFound();
            }

            _context.Story_Seeds.Remove(story_seeds);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Story_seedsExists(int id)
        {
            return _context.Story_Seeds.Any(e => e.seed_id == id);
        }
    }
}