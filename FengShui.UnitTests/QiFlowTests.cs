//----qi spreads from the door, solid furniture blocks it, rugs don't
using FengShui.Api.RulesEngine;
using FengShui.UnitTests.Support;

namespace FengShui.UnitTests;

/// <summary>
/// tests for the breadth-first search from the door
/// </summary>
public class QiFlowTests
{
    [Test]
    public void Trace_EmptyRoom_ReachesTheWindow()
    {
        var result = QiFlow.Trace(TestData.MayasBedroom(), []);

        Assert.That(result.ReachesWindow, Is.True);
    }

    [Test]
    public void Trace_EmptyRoom_TakesTheShortestPath()
    {
        var result = QiFlow.Trace(TestData.MayasBedroom(), []);

        //------straight up column 5, from the door at row 16 to the window at row 1, is 16 squares
        Assert.That(result.Path, Has.Count.EqualTo(16));
    }

    [Test]
    public void Trace_MayasStart_BedBlocksTheWindow()
    {
        var result = QiFlow.Trace(TestData.MayasBedroom(), TestData.MayasStart());

        Assert.That(result.ReachesWindow, Is.False);
    }

    [Test]
    public void Trace_CornerBoxedInByTwoNightstands_IsStuck()
    {
        //---one nightstand to the right of the corner and one under it leaves 2 squares qi can't get to
        var pieces = new[] { TestData.Put("nightstand", 2, 1), TestData.Put("nightstand", 1, 3) };

        var result = QiFlow.Trace(TestData.MayasBedroom(), pieces);

        Assert.That(result.Stuck, Is.EquivalentTo(new[] { (1, 1), (1, 2) }));
    }

    [Test]
    public void Trace_RugOverTheDoorway_DoesNotBlock()
    {
        //-------the rug covers the whole doorway but it's flat, so qi goes over it
        var result = QiFlow.Trace(TestData.MayasBedroom(), [TestData.Put("rug", 1, 11)]);

        Assert.That(result.ReachesWindow, Is.True);
    }
}