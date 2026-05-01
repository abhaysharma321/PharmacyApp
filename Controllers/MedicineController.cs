using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PharmacyApp.Models;
using PharmacyApp.Service;

namespace PharmacyApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicineController : ControllerBase
    {
        private readonly MedicineService _service = new MedicineService();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.GetAll());
        }

        [HttpPost]
        public IActionResult Add([FromBody] Medicine medicine)
        {
            _service.Add(medicine);
            return Ok(new { message = "Medicine added successfully" });
        }
    }
}
