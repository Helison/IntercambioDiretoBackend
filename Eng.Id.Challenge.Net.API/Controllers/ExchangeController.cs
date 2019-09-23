using Eng.Id.Challenge.Net.Interface.Dtos;
using Eng.Id.Challenge.Net.Interface.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Eng.Id.Challenge.Net.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExchangeController : ControllerBase
    {
        private readonly IExchangeService service;

        public ExchangeController(IExchangeService service)
        {
            this.service = service;
        }

        // GET api/values
        [HttpGet]
        public ActionResult<IEnumerable<ExchangeDto>> GetAll()
        {
            return Ok(service.GetAll());
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public ActionResult<string> Get(int id)
        {
            return "value";
        }

        // POST api/values
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/values/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/values/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}