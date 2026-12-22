namespace VapeShopInventoryAPI.Api;

public enum RestockDraftLineStatus
{
    Valid = 1,
    UnknownProduct = 2,
    InvalidQuantity = 3,
    InvalidUnitCost = 4,
    Duplicate = 5
}
