using CustomizableDifficulty.Core;
using Xunit;

namespace CustomizableDifficulty.Tests;

public class PageLoopTests
{
    [Fact]
    public void A_missing_script_is_installed_once_and_then_only_probed()
    {
        var loop = new PageLoop();

        Assert.Equal(PageSend.Probe, loop.Step(0, null));
        Assert.Equal(PageSend.Nothing, loop.Step(0.1, PageAnswer.Missing));
        Assert.Equal(PageSend.Install, loop.Step(0.2, null));
        Assert.Equal(PageSend.Nothing, loop.Step(0.3, PageAnswer.Ok));
        Assert.True(loop.IsInstalled);
        Assert.Equal(PageSend.Nothing, loop.Step(0.5, null));
        Assert.Equal(PageSend.Probe, loop.Step(1.4, null));
    }

    [Fact]
    public void Refresh_sends_the_script_again_only_while_installed()
    {
        var loop = new PageLoop();
        loop.Refresh();
        Assert.Equal(PageSend.Probe, loop.Step(0, null));
        loop.Step(0.1, PageAnswer.Missing);
        loop.Step(0.2, null);
        loop.Step(0.3, PageAnswer.Ok);

        loop.Refresh();

        Assert.Equal(PageSend.Install, loop.Step(0.4, null));
    }

    [Fact]
    public void A_failed_install_waits_before_trying_again()
    {
        var loop = new PageLoop();
        loop.Step(0, null);
        loop.Step(0.1, PageAnswer.Missing);
        loop.Step(0.2, null);
        loop.Step(0.3, "error: boom");

        Assert.Equal(PageSend.Probe, loop.Step(1.5, null));
        loop.Step(1.6, PageAnswer.Missing);
        Assert.Equal(PageSend.Probe, loop.Step(2.7, null));
        loop.Step(2.8, PageAnswer.Missing);
        Assert.Equal(PageSend.Install, loop.Step(31, null));
    }

    [Fact]
    public void A_call_with_no_answer_is_given_up()
    {
        var loop = new PageLoop();
        loop.Step(0, null);

        Assert.Equal(PageSend.Nothing, loop.Step(4, null));
        Assert.Equal(PageSend.Nothing, loop.Step(5.1, null));
        Assert.Equal(PageSend.Probe, loop.Step(6.2, null));
    }

    [Fact]
    public void Closing_the_screen_clears_installed()
    {
        var loop = new PageLoop();
        loop.Step(0, null);
        loop.Step(0.1, PageAnswer.Ok);
        Assert.True(loop.IsInstalled);

        loop.Step(1.2, null);
        loop.Step(1.3, PageAnswer.NoPage);

        Assert.False(loop.IsInstalled);
    }

    [Fact]
    public void A_late_answer_to_an_old_call_is_dropped()
    {
        var slot = new ReplySlot();
        var old = slot.Open();
        var now = slot.Open();

        slot.Offer(old, "ok");
        Assert.Null(slot.Take());
        slot.Offer(now, "ok");
        Assert.Equal("ok", slot.Take());
    }
}
