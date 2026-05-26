using Microsoft.AspNetCore.Mvc;
using MvcCoreAWSDynamoDb.Models;
using MvcCoreAWSDynamoDb.Services;
using System.Threading.Tasks;

namespace MvcCoreAWSDynamoDb.Controllers
{
    public class CochesController : Controller
    {
        private ServiceDynamoDb service;
        public CochesController(ServiceDynamoDb service)
        {
            this.service = service;
        }
        public async Task<IActionResult> Index()
        {
            List<Coche> coches = await this.service.GetCochesAsync();
            return View(coches);
        }
        [HttpPost]
        public async Task<IActionResult> Index(string marca)
        {
            List<Coche> coches = await this.service.GetCochesMarcaAsync(marca);
            return View(coches);
        }
        public async Task<IActionResult> Details(int id)
        {
            Coche coche = await this.service.FindCocheAsync(id);
            return View(coche);
        }
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Coche coche)
        {
            
            await this.service.CreateCocheAsync(coche);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            await this.service.DeleteCocheAsync(id);
            return RedirectToAction("Index");
        }
        
    }
}
