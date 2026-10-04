namespace Advertisement.Application.Features.CaseSeries.Dtos;

public record CaseSeriesResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int StoreId { get; set; }
    public int Items { get; set; }
}
