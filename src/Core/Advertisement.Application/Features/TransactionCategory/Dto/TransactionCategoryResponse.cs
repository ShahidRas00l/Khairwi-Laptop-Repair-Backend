namespace Advertisement.Application.Features.TransactionCategory.Dto;

public record TransactionCategoryResponse
{
    public int Id { get; init; }
    public string Name { get; init; } = default!;
}
