using VapeShopInventoryAPI.Api;

namespace VapeShopInventoryAPI.Tests;

public class RestockDraftLineValidatorTests
{
    [Test]
    public void Validate_ValidDraftLine_ReturnsValid()
    {
        var draftLine = new RestockDraftLine(ProductId: 101, Quantity: 1, UnitCost: 10m);
        List<RestockDraftLine> draftLines = [draftLine];
        HashSet<int> productIds = [101];

        List<RestockDraftLineResult> results = RestockDraftLineValidator.Validate(draftLines, productIds);

        Assert.That(results, Has.Count.EqualTo(1));
        Assert.That(results[0].Status, Is.EqualTo(RestockDraftLineStatus.Valid));
    }
}
