using Advertisement.Domain.Enums;

namespace Advertisement.Domain.Entities;

public class Model
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Make Make { get; set; }
}
