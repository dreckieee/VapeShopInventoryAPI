namespace VapeShopInventoryAPI.Api;

public record RestockDraftLine(int ProductId, int Quantity, decimal? UnitCost);
