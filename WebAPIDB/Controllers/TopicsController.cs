using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIDB.Data;
using WebAPIDB.Models.Topics;

namespace WebAPIDB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TopicsController(AppDbContext appDbContext, IMapper mapper) : ControllerBase
    {
        [HttpGet("all")]
        public async Task<IActionResult> GetAllTopics()
        {
            var model = await appDbContext.Topics
                .Where(t => t.ParentId == null)
                .OrderBy(t => t.Priority)
                .ProjectTo<TopicItemModel>(mapper.ConfigurationProvider)
                .ToListAsync();
            return Ok(model);
        }
    }
}
