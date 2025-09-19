using AutoMapper;
using ProjetoExemplo.Application.Dto;
using ProjetoExemplo.Domain.Entities;

namespace ProjetoExemplo.Application.AutoMapper
{
    public class DtoToDomainMappingProfile : Profile
    {
        public DtoToDomainMappingProfile()
        {
            CreateMap<BancoOutputDto, BancoEntity>();
            CreateMap<CadastrarBancoInputDto, BancoEntity>();
            CreateMap<BoletoOutputDto, BoletoEntity>();
            CreateMap<CadastrarBoletoInputDto, BoletoEntity>();
        }
    }
}