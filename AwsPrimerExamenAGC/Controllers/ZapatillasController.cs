using AwsPrimerExamenAGC.Models;
using AwsPrimerExamenAGC.Repositories;
using AwsPrimerExamenAGC.Services;
using Microsoft.AspNetCore.Mvc;

namespace AwsPrimerExamenAGC.Controllers
{
    public class ZapatillasController : Controller
    {
        private readonly RepositoryZapatillas repository;
        private readonly ServiceStorageS3 serviceStorageS3;
        private readonly IConfiguration configuration;

        public ZapatillasController(RepositoryZapatillas repository, ServiceStorageS3 serviceStorageS3, IConfiguration configuration)
        {
            this.repository = repository;
            this.serviceStorageS3 = serviceStorageS3;
            this.configuration = configuration;
        }

        public async Task<IActionResult> Index()
        {
            var zapatillas = await repository.GetZapatillasAsync();
            return View(zapatillas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Zapatilla zapatilla, IFormFile imagenFile)
        {
            if (imagenFile == null || imagenFile.Length == 0)
            {
                ModelState.AddModelError(nameof(Zapatilla.Imagen), "Debes seleccionar una imagen.");
            }

            ModelState.Remove(nameof(Zapatilla.Imagen));

            if (!ModelState.IsValid)
            {
                return View(zapatilla);
            }

            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(imagenFile.FileName)}";
            var s3Key = $"zapas/{fileName}";

            await using (var stream = imagenFile.OpenReadStream())
            {
                await serviceStorageS3.UploadFileAsync(s3Key, stream);
            }

            zapatilla.Imagen = fileName;
            zapatilla.IdProducto = await repository.GetNextIdProductoAsync();

            await repository.CreateZapatilla(zapatilla);
            return RedirectToAction(nameof(Index));
        }
    }
}
