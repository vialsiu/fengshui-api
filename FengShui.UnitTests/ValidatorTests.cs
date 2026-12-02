//---the small checks on what admins and players send in
using FengShui.Api.DTOs;
using FengShui.Api.Mapping;
using FengShui.Api.Models;
using FengShui.Api.Validation;

namespace FengShui.UnitTests;

/// <summary>
/// tests for enum text and the validators
/// </summary>
public class ValidatorTests
{
    [Test]
    public void EnumText_Number_IsNotAccepted()
    {
        //------"1" would sneak through Enum.TryParse as the second value, EnumText only takes real names
        Assert.That(EnumText.TryParse<Element>("1", out _), Is.False);
    }

    [Test]
    public void FurnitureTypeValidator_CapitalLetterInCode_IsRejected()
    {
        var dto = new FurnitureTypeCreateDTO { Code = "Bed", Name = "Bed", Width = 6, Height = 8 };

        Assert.That(FurnitureTypeValidator.Validate(dto), Does.Contain("lowercase"));
    }

    [Test]
    public void RoomValidator_DoorAndWindowOnTheSameStretch_Overlap()
    {
        var room = new RoomCreateDTO
        {
            Name = "Test room", Kind = "bedroom", Cols = 14, Rows = 16, NorthWall = "top",
            Door = new OpeningDTO { Wall = "bottom", From = 2, To = 6 },
            Window = new OpeningDTO { Wall = "bottom", From = 4, To = 9 }
        };

        Assert.That(RoomValidator.Validate(room), Does.Contain("overlap"));
    }

    [Test]
    public void RequestValidator_SameFurnitureListedTwice_IsRejected()
    {
        var dto = new RequestCreateDTO
        {
            ClientId = 1, RoomId = 1, Concern = "sleep", Quote = "I can't sleep.",
            Inventory =
            [
                new InventoryItemDTO { Furniture = "bed", Owned = 1 },
                new InventoryItemDTO { Furniture = "bed", Owned = 1 }
            ]
        };

        Assert.That(RequestValidator.Validate(dto), Does.Contain("more than once"));
    }

    [Test]
    public void PlayerValidator_PasswordWithoutSymbol_IsRejected()
    {
        //------long enough with upper, lower and a number, but no symbol
        var dto = new PlayerCreateDTO { Name = "Sofia", Email = "sofia@fengshui.test", Password = "Harmony2026" };

        Assert.That(PlayerValidator.Validate(dto), Does.Contain("symbol"));
    }
}
