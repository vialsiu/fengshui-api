using FengShui.Client.Models;

namespace FengShui.Client.Game;

/// <summary>
/// the furniture in a room while the player moves it around, the page only draws it
/// </summary>
//--kept out of the razor page so the rules for moving, turning and counting are in one plain class
public class RoomEditor
{
    private readonly Dictionary<string, FurnitureType> types;
    private readonly List<InventoryItem> inventory;
    private readonly List<Placement> start;

    /// <summary>the room being fixed</summary>
    public Room Room { get; }

    /// <summary>every piece in the room right now</summary>
    public List<Placement> Pieces { get; } = new List<Placement>();

    /// <summary>
    /// sets up the room with the client's own messy layout
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="allTypes">every kind of furniture, for sizes and names</param>
    /// <param name="inventory">what the client owns</param>
    /// <param name="startPieces">how the room looked when they asked for help</param>
    public RoomEditor(Room room, IEnumerable<FurnitureType> allTypes, List<InventoryItem> inventory, IEnumerable<Placement> startPieces)
    {
        Room = room;
        //-------looked up by code all the time, so a dictionary instead of searching a list
        types = allTypes.Where(t => t.Code != null).ToDictionary(t => t.Code!);
        this.inventory = inventory;
        start = startPieces.ToList();
        Reset();
    }

    /// <summary>
    /// the kind of furniture a piece is
    /// </summary>
    public FurnitureType TypeOf(string code) => types[code];

    /// <summary>
    /// how many squares wide and deep a piece is, turned pieces swap the two
    /// </summary>
    public (int Width, int Height) SizeOf(Placement piece)
    {
        var type = types[piece.Furniture!];
        return piece.Rotation % 180 == 0 ? (type.Width, type.Height) : (type.Height, type.Width);
    }

    /// <summary>
    /// how many of a piece the client owns that aren't in the room yet
    /// </summary>
    public int Remaining(string code)
    {
        var owned = inventory.FirstOrDefault(i => i.Furniture == code)?.Owned ?? 0;
        return owned - Pieces.Count(p => p.Furniture == code);
    }

    /// <summary>
    /// puts a piece from the client's furniture into the first free space it fits, like carrying it into the room
    /// </summary>
    /// <returns>the new piece, or null if they have none left or there's no free space big enough</returns>
    public Placement? AddWhereItFits(string code)
    {
        if (Remaining(code) <= 0)
            return null;

        var piece = new Placement { Furniture = code, Rotation = 0 };
        var (width, height) = SizeOf(piece);

        //---tries every square from the top-left, row by row, until the piece doesn't land on anything
        for (var row = 1; row + height - 1 <= Room.Rows; row++)
        {
            for (var col = 1; col + width - 1 <= Room.Cols; col++)
            {
                piece.Col = col;
                piece.Row = row;
                if (!Pieces.Any(other => Overlaps(piece, other)))
                {
                    Pieces.Add(piece);
                    return piece;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// true if two pieces would stand on the same squares, a rug is flat so things can stand on it
    /// </summary>
    public bool Overlaps(Placement a, Placement b)
    {
        if (types[a.Furniture!].IsFlat || types[b.Furniture!].IsFlat)
            return false;

        var (aWidth, aHeight) = SizeOf(a);
        var (bWidth, bHeight) = SizeOf(b);

        //------two rectangles overlap unless one is completely to the side of, above or below the other
        return a.Col < b.Col + bWidth && b.Col < a.Col + aWidth
            && a.Row < b.Row + bHeight && b.Row < a.Row + aHeight;
    }

    /// <summary>
    /// moves a piece so its top-left corner is on a square, pushed back in if it would stick out of the room
    /// </summary>
    public void MoveTo(Placement piece, int col, int row)
    {
        var (width, height) = SizeOf(piece);
        piece.Col = Math.Clamp(col, 1, Math.Max(1, Room.Cols - width + 1));
        piece.Row = Math.Clamp(row, 1, Math.Max(1, Room.Rows - height + 1));
    }

    /// <summary>
    /// turns a piece a quarter turn, the same way the api counts rotation
    /// </summary>
    public void Rotate(Placement piece)
    {
        piece.Rotation = (piece.Rotation + 90) % 360;
        //--------a turned piece can poke out of the room, so it's nudged back in
        MoveTo(piece, piece.Col, piece.Row);
    }

    /// <summary>
    /// takes a piece out of the room and back into the client's furniture
    /// </summary>
    public void Remove(Placement piece) => Pieces.Remove(piece);

    /// <summary>
    /// puts the room back the way the client left it
    /// </summary>
    public void Reset() => Load(start);

    /// <summary>
    /// puts pieces in the room, like the layout the player saved last time
    /// </summary>
    public void Load(IEnumerable<Placement> pieces)
    {
        Pieces.Clear();
        //------copies, so moving pieces never changes the layout they came from
        Pieces.AddRange(pieces.Select(p => new Placement { Furniture = p.Furniture, Col = p.Col, Row = p.Row, Rotation = p.Rotation }));
    }

    /// <summary>
    /// the codes of everything the client owns, in the order they listed it
    /// </summary>
    public IEnumerable<string> OwnedCodes() =>
        inventory.Where(i => i.Furniture != null && types.ContainsKey(i.Furniture)).Select(i => i.Furniture!);

    /// <summary>
    /// how many of a piece the client owns in total
    /// </summary>
    public int Owned(string code) => inventory.FirstOrDefault(i => i.Furniture == code)?.Owned ?? 0;
}
