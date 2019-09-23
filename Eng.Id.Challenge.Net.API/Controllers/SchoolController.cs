using Eng.Id.Challenge.Net.Interface.Dtos;
using Eng.Id.Challenge.Net.Interface.Services;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Eng.Id.Challenge.Net.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : Controller
    {
        private readonly ISchoolService service;

        public SchoolController(ISchoolService service)
        {
            this.service = service;
        }

        [HttpGet]
        public ActionResult<List<SchoolDto>> GetAll()
        {
            return Ok(service.GetAll());
        }

        [HttpGet("{id}")]
        public ActionResult<SchoolDto> Get(int id)
        {
            return Ok(service.GetSingle(id));
        }
    }
}