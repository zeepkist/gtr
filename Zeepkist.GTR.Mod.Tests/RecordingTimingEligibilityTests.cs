using TNRD.Zeepkist.GTR.Ghosting.Recording;
using Xunit;

namespace Zeepkist.GTR.Mod.Tests;

public class RecordingTimingEligibilityTests
{
    [Theory]
    [InlineData(true, 1, false, true, true)]
    [InlineData(true, 2, false, false, false)]
    [InlineData(false, 1, true, false, true)]
    [InlineData(false, 2, true, false, false)]
    [InlineData(false, 1, false, false, false)]
    [InlineData(false, 1, true, true, false)]
    public void ModeEligibilityPreservesOnlineAndAllowsSoloOfflineTimeTrials(
        bool online, int localPlayers, bool soloTimeTrial, bool editorTest, bool expected)
    {
        Assert.Equal(expected, RecordSubmissionEligibility.AllowsMode(online, localPlayers, soloTimeTrial, editorTest));
    }

    [Fact]
    public void ControlsBeforeReleaseDoNotDiscardTheRun()
    {
        var timing = new RecordingTimingEligibility();
        timing.RestrictedControlUsed();
        Assert.False(timing.Observe(0f, 0.02f));
        timing.Start(1f, 0.02f);
        Assert.True(timing.Observe(1f, 0.02f));
    }

    [Fact]
    public void OpeningPauseMenuDiscardsEvenAtNormalTimeScale()
    {
        var timing = new RecordingTimingEligibility();
        timing.Start(1f, 0.02f);
        timing.RestrictedControlUsed();
        timing.Start(1f, 0.02f);
        Assert.False(timing.Observe(1f, 0.02f));
    }

    [Theory]
    [InlineData(0f, 0.02f)]
    [InlineData(0.25f, 0.02f)]
    [InlineData(2f, 0.02f)]
    [InlineData(1f, 0.03f)]
    public void ChangingAndRestoringTimingCannotRestoreEligibility(float scale, float interval)
    {
        var timing = new RecordingTimingEligibility();
        timing.Start(1f, 0.02f);
        Assert.False(timing.Observe(scale, interval));
        Assert.False(timing.Observe(1f, 0.02f));
    }

    [Fact]
    public void ReleasingAtReducedTimeScaleDiscardsTheRun()
    {
        var timing = new RecordingTimingEligibility();
        timing.Start(0.25f, 0.02f);
        Assert.False(timing.Observe(1f, 0.02f));
    }
}
