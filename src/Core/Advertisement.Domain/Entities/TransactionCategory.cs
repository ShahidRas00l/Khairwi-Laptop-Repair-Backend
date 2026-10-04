namespace Advertisement.Domain.Entities;

public class TransactionCategory
{
    public int Id { get; set; }

    public string Name { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = default!;
}
