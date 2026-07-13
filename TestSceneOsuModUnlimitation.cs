// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Osu.Mods;

namespace osu.Game.Rulesets.Osu.Tests.Mods
{
    public partial class TestSceneOsuModUnlimitation
    {
        [Test]
        public void TestApplyToDifficultyCustomValues()
        {
            var mod = new OsuModUnlimitation
            {
                CircleSize = { Value = -123.4f },
                ApproachRate = { Value = 9999.9f },
                DrainRate = { Value = -500.2f },
                OverallDifficulty = { Value = 10000f }
            };

            var difficulty = new BeatmapDifficulty();
            mod.ApplyToDifficulty(difficulty);

            Assert.That(difficulty.CircleSize, Is.EqualTo(-123.4f).Within(1e-3f));
            Assert.That(difficulty.ApproachRate, Is.EqualTo(9999.9f).Within(1e-3f));
            Assert.That(difficulty.DrainRate, Is.EqualTo(-500.2f).Within(1e-3f));
            Assert.That(difficulty.OverallDifficulty, Is.EqualTo(10000f).Within(1e-3f));
        }
    }
}
