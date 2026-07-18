using ABCPharmacyapi.Models;
using Fluent.Infrastructure.FluentModel;
using Microsoft.AspNetCore.Mvc;

namespace ABCPharmacyapi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MedicineController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<MedicineController> _logger;
        private readonly ApplicationDbContext objEntity;

        public MedicineController(ILogger<MedicineController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            objEntity = context;
        }


      //  PharmacyContext objEntity = new PharmacyContext();

        //[HttpGet(Name = "GetMedicine")]
        //public IEnumerable<WeatherForecast> Get()
        //{
        //    return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    {
        //        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //        TemperatureC = Random.Shared.Next(-20, 55),
        //        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //    })
        //    .ToArray();
        //}

        [HttpGet]
        [Route("GetMedicines")]
        public IQueryable<MedicineInventory> GetMedicines()
        {
            try
            {
                return objEntity.MedicineInventories;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Route("InsertMedicineDetails")]
        public IActionResult PostMedicine(MedicineInventory data)
        {
            string message = "";
            if (data != null)
            {
                try
                {
                    objEntity.MedicineInventories.Add(data);
                    int result = objEntity.SaveChanges();
                    if (result > 0)
                    {
                        message = "Medicine has been sussfully added";
                    }
                    else
                    {
                        message = "faild";
                    }
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return Ok(message);
        }

        [HttpPut]
        [Route("UpdateMedicineDetails")]
        public IActionResult PutMedicineMaster(MedicineInventory inv)
        {
            string message = "";
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                MedicineInventory objMedicine = new MedicineInventory();
                objMedicine = objEntity.MedicineInventories.Find(inv.Name);
                if (objMedicine != null)
                {
                    objMedicine.Name = inv.Name;
                    objMedicine.ExpiryDate = inv.ExpiryDate;
                    objMedicine.Price = inv.Price;
                    objMedicine.Brand = inv.Brand;
                    objMedicine.Quantity = inv.Quantity;
                    objMedicine.Notes = inv.Notes;
                }
                int result = objEntity.SaveChanges();
                if (result > 0)
                {
                    message = "Medicine has been sussfully updated";
                }
                else
                {
                    message = "faild";
                }
            }
            catch (Exception)
            {
                throw;
            }
            return Ok(message);
        }

        [HttpDelete]
        [Route("DeleteMedicineDetails")]
        public IActionResult DeleteMedicine(string name)
        {
            string message = "";
            MedicineInventory medicineInventory = objEntity.MedicineInventories.Find(name);
            objEntity.MedicineInventories.Remove(medicineInventory);
            int result = objEntity.SaveChanges();
            if (result > 0)
            {
                message = "Medicine has been sussfully deleted";
            }
            else
            {
                message = "faild";
            }
            return Ok(message);
        }

    }
}
