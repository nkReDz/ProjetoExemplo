using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Application.Dto.Validators;
using ProjetoExemplo.Application.Interfaces;
using ProjetoExemplo.Application.Services;
using ProjetoExemplo.Bus;
using ProjetoExemplo.Data.Contexts;
using ProjetoExemplo.Data.UnitOfWork;
using ProjetoExemplo.Domain.CommandHandlers;
using ProjetoExemplo.Domain.Commands;
using ProjetoExemplo.Domain.Core.Bus;
using ProjetoExemplo.Domain.Core.Notifications;
using ProjetoExemplo.Domain.Entities;
using ProjetoExemplo.Domain.Interfaces.UnitOfWork;

namespace ProjetoExemplo.IoC
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection ResolveDependencies(this IServiceCollection services)
        {
            services.InstallUnitOfWork();
            services.InstallHttpContext();
            services.InstallBus();
            services.InstallServices();
            services.InstallDataBaseContext();
            services.InstallEvents();
            services.InstallCommands();
            services.InstallValidators();

            return services;
        }

        private static void InstallUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }

        private static void InstallHttpContext(this IServiceCollection services)
        {
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }

        private static void InstallBus(this IServiceCollection services)
        {
            services.AddScoped<IMediatorHandler, MediatorHandler>();
        }

        private static void InstallServices(this IServiceCollection services)
        {
            services.AddScoped<IBancoAppService, BancoAppService>();
            services.AddScoped<IBoletoAppService, BoletoAppService>();
        }

        private static void InstallDataBaseContext(this IServiceCollection services)
        {
            services.AddDbContext<MainContext>();
        }

        private static void InstallEvents(this IServiceCollection services)
        {
            services.AddScoped<INotificationHandler<DomainNotification>, DomainNotificationHandler>();
        }

        private static void InstallCommands(this IServiceCollection services)
        {
            services.AddScoped<IRequestHandler<CadastrarBancoCommand, BancoEntity>, CadastrarBancoCommandHandler>();
            services.AddScoped<IRequestHandler<CadastrarBoletoCommand, BoletoEntity>, CadastrarBoletoCommandHandler>();
        }

        private static void InstallValidators(this IServiceCollection services)
        {
            services.AddScoped<IValidator<CadastrarBancoInputDto>, CadastrarBancoInputDtoValidation>();
            services.AddScoped<IValidator<ConsultarBancoPorCodigoInputDto>, ConsultarBancoPorCodigoInputDtoValidation>();
            services.AddScoped<IValidator<ConsultarBoletoPorIdInputDto>, ConsultarBoletoPorIdInputDtoValidation>();
            services.AddScoped<IValidator<CadastrarBoletoInputDto>, CadastrarBoletoInputDtoValidation>();
        }
    }
}