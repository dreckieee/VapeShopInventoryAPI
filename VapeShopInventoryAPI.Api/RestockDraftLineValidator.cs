namespace VapeShopInventoryAPI.Api;

public static class RestockDraftLineValidator
{
    public static List<RestockDraftLineResult> Validate(List<RestockDraftLine> draftLines, HashSet<int> productIds)
    {
        if (draftLines is null)
        {
            throw new ArgumentNullException(nameof(draftLines));
        }

        if (productIds is null)
        {
            throw new ArgumentNullException(nameof(productIds));
        }

        HashSet<int> duplicatedProductIds = draftLines
            .GroupBy(dl => dl.ProductId)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();
        List<RestockDraftLineResult> results = [];

        foreach (RestockDraftLine draftLine in draftLines)
        {
            RestockDraftLineStatus status = GetStatus(draftLine, productIds);

            if (status == RestockDraftLineStatus.Valid && duplicatedProductIds.Contains(draftLine.ProductId))
            {
                status = RestockDraftLineStatus.Duplicate;
            }

            results.Add(new RestockDraftLineResult(draftLine, status));
        }

        return results;
    }

    private static RestockDraftLineStatus GetStatus(RestockDraftLine draftLine, HashSet<int> productIds)
    {
        if (!productIds.Contains(draftLine.ProductId))
        {
            return RestockDraftLineStatus.UnknownProduct;
        }

        if (draftLine.Quantity <= 0)
        {
            return RestockDraftLineStatus.InvalidQuantity;
        }

        if (draftLine.UnitCost < 0)
        {
            return RestockDraftLineStatus.InvalidUnitCost;
        }

        return RestockDraftLineStatus.Valid;
    }
}
