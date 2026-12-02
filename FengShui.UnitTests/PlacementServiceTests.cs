//------the checks every layout goes through before it's saved or scored
using FengShui.Api.Data.Seed;
using FengShui.Api.DTOs;
using FengShui.Api.Models;
using FengShui.Api.Services;
using FengShui.UnitTests.Support;

namespace FengShui.UnitTests;

/// <summary>
/// tests for fitting, overlapping and owning furniture
/// </summary>
public class PlacementServiceTests
{
    private PlacementService _service = null!;

    //----a fresh service with fake storage before every test, so tests can't affect each other
    [SetUp]
    public void SetUp()
    {
        var playersRoom = new Room
        {
            Id = 9, Name = "Sofia's bedroom", Kind = RoomKind.Bedroom, Cols = 14, Rows = 12, PlayerId = 5,
            DoorWall = Wall.Left, DoorFrom = 2, DoorTo = 6, WindowWall = Wall.Top, WindowFrom = 5, WindowTo = 11,
            NorthWall = Wall.Top
        };

        _service = new PlacementService(
            new FakeRoomRepository([TestData.MayasBedroom(), playersRoom]),
            new FakeRequestRepository([TestData.MayasRequest()]),
            new FakeFurnitureTypeRepository(FurnitureTypeSeed.All));
    }

    private static PlacementDTO Piece(string code, int col, int row, int rotation = 0)
    {
        return new PlacementDTO { Furniture = code, Col = col, Row = row, Rotation = rotation };
    }

    //--------maya's fixed room written as dtos, the way the frontend would send it
    private static List<PlacementDTO> MayasFixed()
    {
        return TestData.MayasFixed()
            .Select(p => Piece(p.FurnitureType.Code, p.Col, p.Row, p.Rotation))
            .ToList();
    }

    [Test]
    public async Task BuildAsync_MayasFixedRoom_IsValid()
    {
        var result = await _service.BuildAsync(1, 1, MayasFixed(), 5, false);

        Assert.Multiple(() =>
        {
            Assert.That(result.Ok, Is.True, result.Error);
            Assert.That(result.Placements, Has.Count.EqualTo(7));
        });
    }

    [Test]
    public async Task BuildAsync_TwoPiecesOnTheSameSquares_Overlap()
    {
        var pieces = new List<PlacementDTO> { Piece("bed", 7, 4, 90), Piece("nightstand", 7, 4) };

        var result = await _service.BuildAsync(1, 1, pieces, 5, false);

        Assert.That(result.Error, Does.Contain("overlap"));
    }

    [Test]
    public async Task BuildAsync_RugUnderTheBed_IsAllowed()
    {
        //---------maya doesn't own a rug, so this uses the player's own room where anything goes
        var pieces = new List<PlacementDTO> { Piece("rug", 3, 3), Piece("bed", 4, 4) };

        var result = await _service.BuildAsync(9, null, pieces, 5, false);

        Assert.That(result.Ok, Is.True, result.Error);
    }

    [Test]
    public async Task BuildAsync_BedOverTheRightWall_SticksOut()
    {
        var result = await _service.BuildAsync(1, 1, [Piece("bed", 12, 1)], 5, false);

        Assert.That(result.Error, Does.Contain("sticks out"));
    }

    [Test]
    public async Task BuildAsync_SecondWardrobe_IsMoreThanSheOwns()
    {
        var pieces = new List<PlacementDTO> { Piece("wardrobe", 10, 15), Piece("wardrobe", 1, 15) };

        var result = await _service.BuildAsync(1, 1, pieces, 5, false);

        Assert.That(result.Error, Does.Contain("only owns 1 wardrobe"));
    }

    [Test]
    public async Task BuildAsync_Sofa_IsNotSomethingSheOwns()
    {
        var result = await _service.BuildAsync(1, 1, [Piece("sofa", 1, 1)], 5, false);

        Assert.That(result.Error, Does.Contain("doesn't own a sofa"));
    }

    [Test]
    public async Task BuildAsync_UnknownFurnitureCode_IsRejected()
    {
        var result = await _service.BuildAsync(1, 1, [Piece("hot_tub", 1, 1)], 5, false);

        Assert.That(result.Error, Does.Contain("hot_tub"));
    }

    [TestCase(45)]
    [TestCase(-90)]
    public async Task BuildAsync_OddRotation_IsRejected(int rotation)
    {
        var result = await _service.BuildAsync(1, 1, [Piece("nightstand", 1, 1, rotation)], 5, false);

        Assert.That(result.Error, Does.Contain("rotation"));
    }

    [Test]
    public async Task BuildAsync_RequestThatDoesNotExist_IsNotFound()
    {
        var result = await _service.BuildAsync(1, 99, [], 5, false);

        Assert.That(result.NotFound, Is.True);
    }

    //---without a request a player can only use their own room, the admin can use any
    [TestCase(5, false, true)]
    [TestCase(7, false, false)]
    [TestCase(null, true, true)]
    public async Task BuildAsync_OwnRoomWithoutARequest(int? playerId, bool isAdmin, bool ok)
    {
        var result = await _service.BuildAsync(9, null, [], playerId, isAdmin);

        Assert.That(result.Ok, Is.EqualTo(ok));
    }
}