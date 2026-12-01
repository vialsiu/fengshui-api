//-----the whole rules engine, with the rules coming from a fake repository instead of sqlite
using FengShui.Api.Data.Seed;
using FengShui.Api.RulesEngine;
using FengShui.Api.RulesEngine.Checks;
using FengShui.UnitTests.Support;

namespace FengShui.UnitTests;

/// <summary>
/// tests for the harmony score
/// </summary>
public class LayoutCheckerTests
{
    //---every check the real app registers
    private static readonly IRuleCheck[] AllChecks =
    [
        new CoffinCheck(), new BedSeesDoorCheck(), new BedSolidWallCheck(), new BedUnderWindowCheck(),
        new MirrorFacesBedCheck(), new DeskSeesDoorCheck(), new DeskKnowledgeCheck(), new SofaSolidWallCheck(),
        new SofaSeesDoorCheck(), new DoorClearCheck(), new QiReachesWindowCheck(), new NoStuckCornersCheck(),
        new PlantWealthCheck()
    ];

    private static LayoutChecker Checker(string? leaveOut = null)
    {
        var rules = RuleSeed.All.Where(r => r.Code != leaveOut);
        return new LayoutChecker(new FakeRuleRepository(rules), AllChecks);
    }

    [Test]
    public async Task CheckAsync_MayasStart_Scores33()
    {
        var result = await Checker().CheckAsync(TestData.MayasBedroom(), TestData.MayasStart(), TestData.MayasRequest());

        Assert.That(result.Harmony, Is.EqualTo(33));
    }

    [Test]
    public async Task CheckAsync_MayasFixed_Scores100()
    {
        var result = await Checker().CheckAsync(TestData.MayasBedroom(), TestData.MayasFixed(), TestData.MayasRequest());

        Assert.That(result.Harmony, Is.EqualTo(100));
    }

    [Test]
    public async Task CheckAsync_RuleWordingDeleted_StopsCounting()
    {
        //---without the coffin rule its 6 broken points disappear: 10 kept out of 24
        var result = await Checker(leaveOut: RuleCodes.Coffin)
            .CheckAsync(TestData.MayasBedroom(), TestData.MayasStart(), TestData.MayasRequest());

        Assert.That(result.Harmony, Is.EqualTo(42));
    }

    [Test]
    public async Task CheckAsync_OwnRoom_NothingCountsDouble()
    {
        //--------no request means no concern, so every rule is just its severity: 7 kept out of 19
        var result = await Checker().CheckAsync(TestData.MayasBedroom(), TestData.MayasStart(), null);

        Assert.That(result.Harmony, Is.EqualTo(37));
    }
}