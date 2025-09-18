using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        public static List<Event> events = new List<Event> { new Event { Id = 1, Title = "h w", Start = new DateTime(), End = new DateTime() },
            new Event { Id = 2, Title = "sleep", Start = new DateTime(), End = new DateTime() }};

        // GET: api/<EventController>
        [HttpGet]
        public IEnumerable<Event> Get()
        {
            return events;
        }

        // GET api/<EventController>/5
        [HttpGet("{id}")]
        public Event Get(int id)
        {
            return events.Find(x => x.Id == id);
        }

        // POST api/<EventController>
        [HttpPost]
        public void Post([FromBody] Event v)
        {
            events.Add(v);
        }

        // PUT api/<EventController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] Event v)
        {
            var index = events.FindIndex(x => x.Id == id);
            events[index].End = v.End;
            events[index].Start = v.Start;
            events[index].Title = v.Title;
        }

        // DELETE api/<EventController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            events.Remove(events.Find(x => x.Id == id));
        }
    }
}
