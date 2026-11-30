using GymApi.Models;
using GymApi.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers
{
    [ApiController]
    [Route("memberlesson")]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson(MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                    .Include(x => x.Lessons)
                    .FirstOrDefaultAsync(x => x.Id == dto.MemberId);

                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(x => x.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new
                    {
                        message = "A tag vagy az óra nem található.",
                        result = (object?)null
                    });
                }

                if (member.Lessons.Any(x => x.Id == dto.LessonId))
                {
                    return Conflict(new
                    {
                        message = "A tag már jelentkezett erre az órára.",
                        result = (object?)null
                    });
                }

                member.Lessons.Add(lesson);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Sikeres jelentkezés.",
                    result = member
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba a jelentkezés során.",
                    result = (object?)null
                });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                    .Include(x => x.Lessons)
                    .FirstOrDefaultAsync(x => x.Id == dto.MemberId);

                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(x => x.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new
                    {
                        message = "A tag vagy az óra nem található.",
                        result = (object?)null
                    });
                }

                if (!member.Lessons.Any(x => x.Id == dto.LessonId))
                {
                    return Conflict(new
                    {
                        message = "A jelentkezés nem található.",
                        result = (object?)null
                    });
                }

                member.Lessons.Remove(lesson);

                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "A jelentkezés sikeresen törölve.",
                    result = member
                });
            }
            catch (Exception)
            {
                return BadRequest(new
                {
                    message = "Hiba a jelentkezés törlésekor.",
                    result = (object?)null
                });
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .Include(x => x.Lessons)
                    .ToListAsync();

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = members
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

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid id)
        {
            try
            {
                var member = await _context.Members
                    .Include(x => x.Lessons)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (member == null)
                {
                    return NotFound(new
                    {
                        message = "A tag nem található.",
                        result = (object?)null
                    });
                }

                return Ok(new
                {
                    message = "Sikeres lekérdezés.",
                    result = member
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
    }
}