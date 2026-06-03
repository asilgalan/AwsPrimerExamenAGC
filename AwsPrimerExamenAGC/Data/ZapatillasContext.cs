using AwsPrimerExamenAGC.Models;
using Microsoft.EntityFrameworkCore;

namespace AwsPrimerExamenAGC.Data
{
    public class ZapatillasContext:DbContext
    {

        public ZapatillasContext(DbContextOptions<ZapatillasContext> options) : base(options) { }   


        public DbSet<Zapatilla> zapatillas { get; set; }

    }
}
