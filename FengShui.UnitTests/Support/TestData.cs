//----the rooms, pieces and requests the tests share, built from the real seed data
using FengShui.Api.Data.Seed;
using FengShui.Api.Models;

namespace FengShui.UnitTests.Support;

/// <summary>
/// ready-made rooms, layouts and requests for the tests
/// </summary>
public static class TestData
{
    /// <summary>
    /// a furniture type from the game's seed data
    /// </summary>
    public static FurnitureType Type(string code)
    {
        return FurnitureTypeSeed.All.First(f => f.Code == code);
    }

    /// <summary>
    /// one placed piece
    /// </summary>
    public static Placement Put(string code, int col, int row, int rotation = 0)
    {
        var type = Type(code);
        return new Placement { FurnitureTypeId = type.Id, FurnitureType = type, Col = col, Row = row, Rotation = rotation };
    }

    /// <summary>
    /// maya's bedroom, the same as the seed: 14 x 16, door on the bottom wall, window on the top
    /// </summary>
    public static Room MayasBedroom()
    {
        return new Room
        {
            Id = 1, Name = "Maya's bedroom", Kind = RoomKind.Bedroom, Cols = 14, Rows = 16,
            DoorWall = Wall.Bottom, DoorFrom = 2, DoorTo = 6,
            WindowWall = Wall.Top, WindowFrom = 5, WindowTo = 11,
            NorthWall = Wall.Top
        };
    }

    /// <summary>
    /// the twins' bedroom, door on the left wall so the bagua is turned
    /// </summary>
    public static Room TwinsBedroom()
    {
        return new Room
        {
            Id = 2, Name = "The twins' bedroom", Kind = RoomKind.Bedroom, Cols = 16, Rows = 16,
            DoorWall = Wall.Left, DoorFrom = 11, DoorTo = 15,
            WindowWall = Wall.Right, WindowFrom = 4, WindowTo = 10,
            NorthWall = Wall.Right
        };
    }

    /// <summary>
    /// declan's home office, door on the top wall
    /// </summary>
    public static Room DeclansOffice()
    {
        return new Room
        {
            Id = 5, Name = "Declan's home office", Kind = RoomKind.Study, Cols = 14, Rows = 12,
            DoorWall = Wall.Top, DoorFrom = 10, DoorTo = 14,
            WindowWall = Wall.Bottom, WindowFrom = 3, WindowTo = 9,
            NorthWall = Wall.Bottom
        };
    }

    /// <summary>
    /// maya's messy room, the same as her seeded starting layout
    /// </summary>
    public static List<Placement> MayasStart()
    {
        return
        [
            Put("bed", 4, 1),
            Put("nightstand", 2, 1),
            Put("nightstand", 10, 1),
            Put("mirror", 6, 16)
        ];
    }

    /// <summary>
    /// maya's room fixed, every rule kept
    /// </summary>
    public static List<Placement> MayasFixed()
    {
        return
        [
            Put("bed", 7, 4, 90),
            Put("nightstand", 13, 2),
            Put("nightstand", 13, 10),
            Put("wardrobe", 10, 15),
            Put("dresser", 1, 7, 90),
            Put("plant", 1, 1),
            Put("mirror", 1, 12, 90)
        ];
    }

    /// <summary>
    /// maya's request with her client, room, inventory and starting layout all loaded
    /// </summary>
    public static Request MayasRequest()
    {
        var room = MayasBedroom();
        return new Request
        {
            Id = 1,
            ClientId = 1,
            Client = new Client { Id = 1, Name = "Maya Lennon", Age = 34 },
            RoomId = room.Id,
            Room = room,
            Concern = Concern.Sleep,
            Quote = "I haven't slept properly since I moved in.",
            Inventory = new List<InventoryItem>
            {
                Own("bed", 1), Own("nightstand", 2), Own("wardrobe", 1),
                Own("dresser", 1), Own("plant", 1), Own("mirror", 1)
            },
            Layouts = new List<Layout>
            {
                new Layout
                {
                    Id = 1, Kind = LayoutKind.Start, Name = "Maya's bedroom as it is",
                    RoomId = room.Id, RequestId = 1, Placements = MayasStart()
                }
            }
        };
    }

    //---one inventory line, with its furniture type set so the code lookups work
    private static InventoryItem Own(string code, int owned)
    {
        var type = Type(code);
        return new InventoryItem { FurnitureTypeId = type.Id, FurnitureType = type, Owned = owned };
    }
}