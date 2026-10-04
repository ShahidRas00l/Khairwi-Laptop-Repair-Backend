namespace Advertisement.Web.Api.Dtos;

public class MonthlyCashReportRequestDto
{
    public IEnumerable<int> Months { get; set; } = [];
    public int Year { get; set; }
    public int StoreId { get; set; }
}
