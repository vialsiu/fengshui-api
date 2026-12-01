//---which squares pieces cover, turned and not
using FengShui.Api.RulesEngine;
using FengShui.UnitTests.Support;

namespace FengShui.UnitTests;

/// <summary>
/// tests for furniture sizes, squares and fitting in the room
/// </summary>
public class GeometryTests
{
    [Test]
    public void Size_QuarterTurn_SwapsWidthAndHeight()
    {
        //------a 6 x 8 bed turned 90 degrees is 8 wide and 6 deep
        Assert.That(Geometry.Size(TestData.Type("bed"), 90), Is.EqualTo((8, 6)));
    }

    [Test]
    public void Cells_Nightstand_CoversFourSquaresFromItsCorner()
    {
        var cells = Geometry.Cells(TestData.Put("nightstand", 2, 3)).ToList();

        Assert.That(cells, Is.EquivalentTo(new[] { (2, 3), (3, 3), (2, 4), (3, 4) }));
    }

    [Test]
    public void FitsIn_BedPastTheRightWall_DoesNotFit()
    {
        //---the room is 14 wide, a 6 wide bed starting at column 10 would reach column 15
        Assert.That(Geometry.FitsIn(TestData.Put("bed", 10, 1), TestData.MayasBedroom()), Is.False);
    }
}