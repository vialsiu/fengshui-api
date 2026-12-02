//--------single rules on their own, each one judged against a small room
using FengShui.Api.Models;
using FengShui.Api.RulesEngine;
using FengShui.Api.RulesEngine.Checks;
using FengShui.UnitTests.Support;

namespace FengShui.UnitTests;

/// <summary>
/// tests for individual rule checks
/// </summary>
public class RuleCheckTests
{
    //---builds the context a check needs, including the qi flow
    private static RuleContext Context(Room room, List<Placement> pieces, Request? request = null)
    {
        return new RuleContext(room, pieces, request, QiFlow.Trace(room, pieces));
    }

    [Test]
    public void Coffin_MayasStart_IsBroken()
    {
        var outcome = new CoffinCheck().Check(Context(TestData.MayasBedroom(), TestData.MayasStart()));

        Assert.That(outcome.IsBroken, Is.True);
    }

    [Test]
    public void Coffin_MayasFixed_IsKept()
    {
        var outcome = new CoffinCheck().Check(Context(TestData.MayasBedroom(), TestData.MayasFixed()));

        Assert.That(outcome, Is.EqualTo(RuleOutcome.Kept));
    }

    [Test]
    public void DeskSeesDoor_BackToTheDoor_IsBroken()
    {
        //------declan's door is on the top wall, at rotation 0 he faces down with his back to it
        var outcome = new DeskSeesDoorCheck().Check(Context(TestData.DeclansOffice(), [TestData.Put("desk", 9, 4)]));

        Assert.That(outcome.IsBroken, Is.True);
    }

    [Test]
    public void MirrorFacesBed_NoBed_DoesNotApply()
    {
        var outcome = new MirrorFacesBedCheck().Check(Context(TestData.MayasBedroom(), [TestData.Put("mirror", 6, 16)]));

        Assert.That(outcome.Applies, Is.False);
    }

    [Test]
    public void DeskSeesDoor_ChairFacingTheDoor_IsKept()
    {
        //------the chair is below the desk and turned to face up, towards declan's door on the top wall
        var pieces = new List<Placement> { TestData.Put("desk", 9, 4), TestData.Put("chair", 10, 8, 180) };

        var outcome = new DeskSeesDoorCheck().Check(Context(TestData.DeclansOffice(), pieces));

        Assert.That(outcome, Is.EqualTo(RuleOutcome.Kept));
    }
}
