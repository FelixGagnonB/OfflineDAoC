using System;
using System.Numerics;

namespace DOL.GS
{
    /// <summary>
    /// An 8v8 bot that is not fighting walks round water when the way round is not much longer. The owner, 2026-11-30: bots in
    /// water move at half their speed (<see cref="PvpWater"/>) and the player's character slower still, so a leg that crosses a
    /// lake or a river leaves the player behind: "I'd prefer if we could rework the legs to stay out of water." A survey of
    /// the 341 legs of the frontier maps (source/tools/pvp_leg_water.py, 2026-11-30) found water in the usual path of 13, most of
    /// them with a dry path no longer than 1.2 times. In a fight the usual path stays: a way round a pond to an enemy 300 units
    /// off is worse than a swim.
    /// </summary>
    public static class PvpDryRoad
    {
        /// <summary>The dry path may be this many times as long as the usual one, and this much longer on top.</summary>
        public const double LongerBy = 1.4;
        public const int PlusUnits = 500;

        /// <summary>On unless switched off (control command dry-road On=0), to compare an evening with and without it.</summary>
        public static bool Enabled { get; set; } = true;

        /// <summary>Whether this walker looks for a dry path first: an 8v8 bot out of a fight and out of the water.</summary>
        public static bool Prefers(GameObject owner) => Enabled && owner is GameBot { IsPvpBot: true, InCombat: false, PvpInWater: false };

        /// <summary>Whether a dry path of that length is taken in place of the usual one of that length (0: the usual one found none).</summary>
        public static bool DetourIsFine(double dryLength, double usualLength) =>
            usualLength <= 0 || dryLength <= usualLength * LongerBy + PlusUnits;

        /// <summary>Whether the dry path found is taken in place of the usual one.</summary>
        public static bool Takes(PathfindingResult dry, ReadOnlySpan<WrappedPathfindingNode> dryNodes, PathfindingResult usual,
            ReadOnlySpan<WrappedPathfindingNode> usualNodes, Vector3 from)
        {
            if (dry.NodeCount <= 0 || dry.Status is PathfindingStatus.NoPathFound or PathfindingStatus.NavmeshUnavailable or PathfindingStatus.NotSet)
                return false;
            return DetourIsFine(Length(dry, dryNodes, from), usual.NodeCount <= 0 ? 0 : Length(usual, usualNodes, from));
        }

        private static double Length(PathfindingResult result, ReadOnlySpan<WrappedPathfindingNode> nodes, Vector3 from)
        {
            double length = 0;
            Vector3 at = from;
            for (int i = 0; i < Math.Min(result.NodeCount, nodes.Length); i++)
            {
                length += Vector3.Distance(at, nodes[i].Position);
                at = nodes[i].Position;
            }
            return length;
        }
    }
}
