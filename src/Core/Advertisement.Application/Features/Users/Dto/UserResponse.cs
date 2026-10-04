namespace Advertisement.Application.Features.Users.Dto;

public record UserResponse
{
    public string UserName { get; set; }

    public string Email { get; set; }

    public int Id { get; set; }

    public string FullName { get; set; }

    public string Notes { get; set; }

    public string Image { get; set; }

    public int Status { get; set; }

    public int RoleId { get; set; }

    public string RoleName { get; set; }

    public string PhoneNumber { get; set; }

    public DateTime CreatedTime { get; set; }

    public DateTime JoinedAt { get; set; }

    public int StoreId { get; set; }
    public string StoreName { get; set; }
    public string StoreAddress { get; set; }

    public string StoreSimpleAddress { get; set; }
    public string PrinterIp { get; set; }
    public string? VatNumber { get; set; } = null;
    public string? ReceiptNotes { get; set; } = null;
}