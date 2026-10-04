using Advertisement.Application.Features.Models.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Models.Mapping;

public class ModelMappingProfile : Profile
{
    public ModelMappingProfile()
    {
        CreateMap<Model, ModelDto>();
        CreateMap<CreateModelDto, Model>();
        CreateMap<UpdateModelDto, Model>();
    }
}
