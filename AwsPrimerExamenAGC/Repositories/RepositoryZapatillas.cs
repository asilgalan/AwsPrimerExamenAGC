using AwsPrimerExamenAGC.Data;
using AwsPrimerExamenAGC.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AwsPrimerExamenAGC.Repositories
{
    public class RepositoryZapatillas
    {

        private readonly ZapatillasContext context;
        public RepositoryZapatillas(ZapatillasContext context)
        {

            this.context = context;
        }


        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {


            return await context.zapatillas.ToListAsync();
        }

        public async Task<int> GetNextIdProductoAsync()
        {
            var maxId = await context.zapatillas
                .Select(z => (int?)z.IdProducto)
                .MaxAsync();
            return (maxId ?? 0) + 1;
        }

        public async Task CreateZapatilla(Zapatilla zapatilla)
        {

            zapatilla.IdProducto = await GetNextIdProductoAsync();
            await context.zapatillas.AddAsync(zapatilla);
            await context.SaveChangesAsync();
        }

    }
}
