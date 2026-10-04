using Advertisement.Application.Features.BookRepairs.Dtos;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.BookRepairs.Mapping;

public class BookRepairMappingProfile : Profile
{
    public BookRepairMappingProfile()
    {
        CreateMap<CreateBookRepairDto, BookRepair>();
        CreateMap<BookRepair, BookRepairResponse>();
    }
}
