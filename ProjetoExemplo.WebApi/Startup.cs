using FluentValidation.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjetoExemplo.IoC;
using ProjetoExemplo.WebApi.Configurations;

namespace ProjetoExemplo.WebApi
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation(x => { });
            services.AddControllers();
            services.AddMediatR(typeof(Startup));
            services.AddAutoMapperSetup();
            //services.AddJwtAuthentication(Configuration);
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            });
            services.AddSwaggerSetup();

            RegisterServices(services);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
                app.UseDeveloperExceptionPage();

            app.UseAuthentication();
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
            app.UseSwaggerSetup();
        }

        private void RegisterServices(IServiceCollection services)
        {
            DependencyInjectionConfig.ResolveDependencies(services);
        }
    }
}