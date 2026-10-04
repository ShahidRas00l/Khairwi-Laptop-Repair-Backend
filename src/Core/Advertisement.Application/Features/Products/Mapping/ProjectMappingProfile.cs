using Advertisement.Application.Features.Products.Dto;
using Advertisement.Domain.Entities;
using AutoMapper;

namespace Advertisement.Application.Features.Products.Mapping;

public class ProjectMappingProfile : Profile
{

    public ProjectMappingProfile()
    {
        CreateMap<ProductStock, ProductStockBatchDto>()
            .ForMember(d => d.VariantId, opt => opt.MapFrom(s => s.VariantId))
            .ForMember(d => d.ModelName, opt => opt.MapFrom(s => s.Variant != null ? s.Variant.Model.Name : null))
            .ForMember(d => d.ColorName, opt => opt.MapFrom(s => s.Variant != null ? s.Variant.Color.Name : null));

        CreateMap<Product, ProductResponse>()
            .ForMember(d => d.SupplierName, ex => ex.MapFrom(s => s.Supplier.Name))
            .ForMember(d => d.CategoryName, ex => ex.MapFrom(s => s.Category.Name))
            .ForMember(d => d.BrandName, ex => ex.MapFrom(s => s.Brand.Name))
            .ForMember(d => d.CaseTypeName, ex => ex.MapFrom(s => s.CaseType.Name))
            .ForMember(d => d.CaseSeriesName, ex => ex.MapFrom(s => s.CaseSeries.Name))
            .ForMember(d => d.MainCategory, ex => ex.MapFrom(s => s.Category.MainCategory))
            .ForMember(d => d.StockBatches, ex => ex.MapFrom(s => s.ProductStocks.OrderBy(ps => ps.PurchasedDate).ToList()))
            .ForMember(d => d.ActiveBatch, ex => ex.MapFrom(s => s.ProductStocks
                .Where(ps => ps.RemainingQuantity > 0)
                .OrderBy(ps => ps.PurchasedDate)
                .FirstOrDefault()));

        CreateMap<CreateProductDto, Product>();

        CreateMap<UpdateProductDto, Product>();
    }
}
