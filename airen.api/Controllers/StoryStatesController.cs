using System;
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
    public class StoryStatesController : ControllerBase
    {
        private readonly AirenDbContext _context;

        public StoryStatesController(AirenDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Story_state>>> GetStory_States()
        {
            return await _context.Story_States.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Story_state>> GetStory_state(DateTime id)
        {
            var story_state = await _context.Story_States.FindAsync(id);

            if (story_state == null)
            {
                return NotFound();
            }

            return story_state;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutStory_state(DateTime id, Story_state story_state)
        {
            if (id != story_state.story_date)
            {
                return BadRequest();
            }

            _context.Entry(story_state).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Story_stateExists(id))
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
        public async Task<ActionResult<Story_state>> PostStory_state(Story_state story_state)
        {
            _context.Story_States.Add(story_state);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetStory_state", new { id = story_state.story_date }, story_state);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStory_state(DateTime id)
        {
            var story_state = await _context.Story_States.FindAsync(id);
            if (story_state == null)
            {
                return NotFound();
            }

            _context.Story_States.Remove(story_state);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Story_stateExists(DateTime id)
        {
            return _context.Story_States.Any(e => e.story_date == id);
        }
    }
}