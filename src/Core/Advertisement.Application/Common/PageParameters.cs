namespace Advertisement.Application.Common;

public record PageParameters
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; } = 10;
}
