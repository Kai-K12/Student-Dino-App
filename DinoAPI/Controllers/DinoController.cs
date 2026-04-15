using Microsoft.AspNetCore.Mvc;
using DinoAPI.Models;
using System.Collections.Generic;

namespace DinoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DinoController : ControllerBase
    {
        // STUDENT COMMENT:
        // Pretending this list is our real database for right now.
        // It makes testing the API way easier before I try to hook up SSMS and Docker!
        // Once this works, I'll swap it out for Entity Framework.
        private static List<Dino> _dinoDatabase = new List<Dino>
        {
            new Dino { Id = 1, Name = "T-Rex", Period = "Cretaceous", Diet = "Carnivore" },
            new Dino { Id = 2, Name = "Stegosaurus", Period = "Jurassic", Diet = "Herbivore" },
            new Dino { Id = 3, Name = "Triceratops", Period = "Cretaceous", Diet = "Herbivore" }
        };

        // STUDENT COMMENT:
        // GET: api/dino
        // Just handing back the whole list of dinos when the client asks for them.
        [HttpGet]
        public ActionResult<IEnumerable<Dino>> GetDinos()
        {
            return Ok(_dinoDatabase);
        }

        // STUDENT COMMENT:
        // POST: api/dino
        // This is where we catch a new dino sent from the client and save it.
        [HttpPost]
        public ActionResult AddDino([FromBody] Dino newDino)
        {
            // Giving the new dino an ID by just adding 1 to the current count. 
            // Kind of a hack, but works for a mock database!
            newDino.Id = _dinoDatabase.Count + 1;
            
            _dinoDatabase.Add(newDino);

            // Returning a 200 OK so the client knows it worked
            return Ok("Dino added successfully! Boom!");
        }
    }
}