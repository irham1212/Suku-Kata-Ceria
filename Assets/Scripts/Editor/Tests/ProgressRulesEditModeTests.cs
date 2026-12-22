using NUnit.Framework;

namespace SukuKataCeria
{
    public sealed class ProgressRulesEditModeTests
    {
        [TestCase(5, 3)]
        [TestCase(4, 2)]
        [TestCase(3, 1)]
        [TestCase(2, 0)]
        [TestCase(0, 0)]
        public void CalculateStars_UsesSpecThresholds(int correct, int expectedStars)
        {
            Assert.That(ProgressRules.CalculateStars(correct), Is.EqualTo(expectedStars));
        }

        [Test]
        public void LevelOne_IsAlwaysUnlocked()
        {
            Assert.That(LevelUnlockRules.IsLevelUnlocked(1, 0), Is.True);
        }

        [TestCase(4, true)]
        [TestCase(3, false)]
        [TestCase(0, false)]
        public void LaterLevel_RequiresFourCorrectAnswers(
            int previousCorrect,
            bool expectedUnlocked)
        {
            Assert.That(
                LevelUnlockRules.IsLevelUnlocked(2, previousCorrect),
                Is.EqualTo(expectedUnlocked));
        }

        [Test]
        public void LevelTwenty_UsesSameUnlockRule()
        {
            Assert.That(LevelUnlockRules.IsLevelUnlocked(20, 4), Is.True);
            Assert.That(LevelUnlockRules.IsLevelUnlocked(20, 3), Is.False);
        }
    }
}
