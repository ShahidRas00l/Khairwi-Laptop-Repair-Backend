namespace Advertisement.Domain.Enums;

public enum DeviceRepairStatus
{
    Pending = 1,
    InRepair = 2,
    SentToLab = 3,
    AwaitingPickup = 4,
    Completed = 5,
    Cancelled = 6
}
