using AutoMapper;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Application.AutoMapper
{
    public class DomainToDtoMappingProfile : Profile
    {
        public DomainToDtoMappingProfile()
        {
            CreateMap<BancoEntity, BancoOutputDto>();
            CreateMap<BoletoEntity, BoletoOutputDto>();
        }
    }
}