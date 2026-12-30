using FluentAssertions;
using Xunit;

namespace PKHeX.Core.Tests.Saves;

public class JoinAvenueShopTests
{
    [Theory]
    [InlineData(0, JoinAvenueShopType5.Raffle, 0)]
    [InlineData(1, JoinAvenueShopType5.Salon, 3)]
    [InlineData(2, JoinAvenueShopType5.Market, 5)]
    [InlineData(3, JoinAvenueShopType5.Cafe, 9)]
    public void ShopTypeTuple_RoundTripsThroughRawValue(byte version, JoinAvenueShopType5 type, byte rank)
    {
        var visitor = new JoinAvenueVisitor5(new byte[JoinAvenueVisitor5.SIZE]);
        visitor.ShopTypeTuple = (version, type, rank);
        visitor.ShopTypeTuple.Should().Be((version, type, rank));

        visitor.DesiredShopTypeTuple = (version, type, rank);
        visitor.DesiredShopTypeTuple.Should().Be((version, type, rank));
    }
}