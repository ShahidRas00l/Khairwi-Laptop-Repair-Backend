namespace Advertisement.Domain.Entities;

public class Currency
{
    public int Id { get; set; }

    public string Code { get; set; } = default!;

    public string Name { get; set; } = default!;

    public string Symbol { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public ICollection<Store> Stores { get; set; } = default!;
}
