using ChronoRecorder;
using Xunit;

namespace ChronoRecorder.Tests
{
    public class DeviceWarningsTests
    {
        [Fact]
        public void TheSameProblem_IsSaidOnce_HoweverOftenRecordingRestarts()
        {
            var warnings = new DeviceWarnings();

            Assert.True(warnings.ShouldTell("microphone", "missing:abc"));
            for (int i = 0; i < 20; i++) Assert.False(warnings.ShouldTell("microphone", "missing:abc"));
        }

        [Fact]
        public void ADeviceThatIsFine_IsNeverMentioned()
        {
            Assert.False(new DeviceWarnings().ShouldTell("microphone", null));
        }

        [Fact]
        public void ADeviceThatCameBackAndWentAgain_IsSaidAgain()
        {
            var warnings = new DeviceWarnings();
            warnings.ShouldTell("microphone", "missing:abc");
            warnings.ShouldTell("microphone", null);   // plugged back in

            Assert.True(warnings.ShouldTell("microphone", "missing:abc"));
        }

        [Fact]
        public void ADifferentProblem_IsSaidAgain()
        {
            var warnings = new DeviceWarnings();
            warnings.ShouldTell("microphone", "missing:abc");

            Assert.True(warnings.ShouldTell("microphone", "missing:def"));   // another device was chosen, and it is gone too
        }

        [Fact]
        public void EachSource_IsFollowedOnItsOwn()
        {
            var warnings = new DeviceWarnings();
            warnings.ShouldTell("microphone", "missing:abc");

            Assert.True(warnings.ShouldTell("game and system sound", "missing:abc"));
            Assert.False(warnings.ShouldTell("microphone", "missing:abc"));
        }
    }
}
