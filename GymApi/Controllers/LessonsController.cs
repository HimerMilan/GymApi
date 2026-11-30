using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("lessons")]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson(NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "Az óra sikeresen létrejött.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba az óra létrehozásakor.",
                    result = (object?)null
                });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await _context.Lessons.ToListAsync();

                if (lessons.Count == 0)
                {
                    return NotFound(new
                    {
                        message = "Nincsenek órák.",
                        result = (object?)null
                    });
                }

                return Ok(new
                {
                    message = "Órák sikeresen lekérdezve.",
                    result = lessons
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba a lekérdezés során.",
                    result = (object?)null
                });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> ById(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = (object?)null
                    });
                }

                return Ok(new
                {
                    message = "Óra sikeresen lekérdezve.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba a lekérdezés során.",
                    result = (object?)null
                });
            }
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update(
            Guid id, UpdateLessonDto dto)
        {
            try
            {
                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = (object?)null
                    });
                }

                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Az óra sikeresen módosítva.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba az óra módosításakor.",
                    result = (object?)null
                });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(Guid id)
        {
            try
            {
                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (lesson == null)
                {
                    return NotFound(new
                    {
                        message = "Az óra nem található.",
                        result = (object?)null
                    });
                }

                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Az óra sikeresen törölve.",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba az óra törlésekor.",
                    result = (object?)null
                });
            }
        }
    }
}