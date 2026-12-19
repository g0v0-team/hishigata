using System.Collections.Generic;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring.Legacy;

namespace osu.Game.Rulesets.Hishigata.Difficulty;

public class HishigataLegacyScoreSimulator : ILegacyScoreSimulator
{
    // Custom rulesets have no osu!stable legacy scores, so these values are only ever probed
    // by the client's score conversion paths. Return neutral values rather than throwing so
    // those paths (including the results screen) can always complete.
    public LegacyScoreAttributes Simulate(IWorkingBeatmap workingBeatmap, IBeatmap playableBeatmap) => default;

    public double GetLegacyScoreMultiplier(IReadOnlyList<Mod> mods, LegacyBeatmapConversionDifficultyInfo difficulty) => 1;
}
