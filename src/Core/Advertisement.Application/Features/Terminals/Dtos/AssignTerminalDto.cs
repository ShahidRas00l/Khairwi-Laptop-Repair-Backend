namespace Advertisement.Application.Features.Terminals.Dtos;

public record AssignTerminalDto(string DojoTerminalId, string Tid, string? Status, int? StoreId);
