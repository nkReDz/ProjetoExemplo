using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProjetoExemplo.Data.Mappings;
using ProjetoExemplo.Util.Connections;

namespace ProjetoExemplo.Data.Contexts
{
    public class MainContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _accessor;

        public MainContext(DbContextOptions<MainContext> options,
        IConfiguration configuration, IHttpContextAccessor accessor) : base(options)
        {
            _configuration = configuration;
            _accessor = accessor;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //var mainConnection = new MainConnection();
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Username=postgres;Password=t8SK10L1A;Database=projetoexemplodb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new BancoMap());
            modelBuilder.ApplyConfiguration(new BoletoMap());
        }
    }
}