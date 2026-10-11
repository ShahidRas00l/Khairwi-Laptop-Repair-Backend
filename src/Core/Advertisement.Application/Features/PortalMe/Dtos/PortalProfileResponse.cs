namespace Advertisement.Application.Features.PortalMe.Dtos;

public record PortalProfileResponse
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int StoreId { get; set; }
    public DateTime? MemberSince { get; set; }
    public List<PortalPermissionDto> Permissions { get; set; } = [];
}

public record PortalPermissionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool Enabled { get; set; }
}
