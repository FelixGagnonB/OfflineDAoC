using System;
using System.Numerics;

namespace DOL.GS
{
    /// <summary>What a healer or caster does on seeing the enemy.</summary>
    public enum PvpOpeningRole
    {
        /// <summary>It goes to its own place behind the fighters, wide of its neighbours, a standoff from the enemy.</summary>
        Behind,
        /// <summary>It goes round to a better angle: off the line of approach, still a standoff from the enemy.</summary>
        Flank,
        /// <summary>It runs the other way for a few seconds, out of the enemy's eye, and comes back in at a flank.</summary>
        Away,
    }

    /// <summary>
    /// The first seconds after a group sees another (docs/PVP-8V8-ROADMAP.md, M14). The owner,
    /// 2026-11-29: "as soon as we see another group, we all spread up, even if they didn't see us.
    /// No one stops and waits. Most of the time ... some casters and healing class would run in
    /// the opposite direction and then come back to try to be ignored or in a better angle."
    /// Measured in two recorded evenings (412 sightings): the first blow fell 5 seconds after
    /// sight, the group was 553 units across at sight and 1,200 four seconds later with half of
    /// it still inside one area mez; the back row had been stopped dead at 3,200 units
    /// (<see cref="PvpPositionWeights.BackRowStopsAt"/>) and closed 351 units against the
    /// fighters' 1,149. Here nobody stops: each member is given a place of its own, drawn once
    /// for the sighting, and those places are pure functions so that they can be tested.
    /// </summary>
    public static class PvpOpening
    {
        /// <summary>One number for a member and a sighting: the same every tick, different from one sighting or member to the next.</summary>
        public static uint Mix(string name, long sightedAt)
        {
            uint hash = 2166136261;
            foreach (char letter in name ?? "")
                hash = (hash ^ letter) * 16777619;
            hash = (hash ^ (uint)sightedAt) * 16777619;
            hash = (hash ^ (uint)(sightedAt >> 32)) * 16777619;
            return hash ^ (hash >> 15);
        }

        /// <summary>A number from -1 to 1 for a member's own salt.</summary>
        public static float Spread(uint mix, uint salt)
        {
            uint value = (mix + salt * 0x9E3779B9u) * 2654435761u;
            return ((value >> 8) & 0xFFFF) / 32767.5f - 1f;
        }

        /// <summary>The role of a healer or caster for this sighting.</summary>
        public static PvpOpeningRole RoleOf(uint mix, PvpPositionWeights weights)
        {
            int draw = (int)(mix % 100);
            if (draw < weights.OpeningAwayShare)
                return PvpOpeningRole.Away;
            if (draw < weights.OpeningAwayShare + weights.OpeningFlankShare)
                return PvpOpeningRole.Flank;
            return PvpOpeningRole.Behind;
        }

        /// <summary>Which end of the line across: the side of its own place.</summary>
        private static float Side(float lateral, uint mix) => lateral != 0 ? Math.Sign(lateral) : Spread(mix, 7) >= 0 ? 1 : -1;

        private static Vector2 Turned(Vector2 direction, float radians)
        {
            float cos = MathF.Cos(radians), sin = MathF.Sin(radians);
            return new Vector2(direction.X * cos - direction.Y * sin, direction.X * sin + direction.Y * cos);
        }

        /// <summary>
        /// Where a healer or caster goes. <paramref name="enemy"/> is the middle of what it sees,
        /// <paramref name="own"/> the middle of its group, <paramref name="lateral"/> where its slot
        /// in the row lies across the line of approach (the sign says which end).
        /// </summary>
        public static Vector2 BackPlace(Vector2 enemy, Vector2 own, float lateral, PvpOpeningRole role, uint mix, double secondsSinceSight,
            PvpPositionWeights weights)
        {
            Vector2 toward = enemy - own;
            if (toward.LengthSquared() < 1)
                return own;
            toward = Vector2.Normalize(toward);
            var across = new Vector2(-toward.Y, toward.X);
            float side = Side(lateral, mix);
            float standoff = weights.OpeningStandoff + Spread(mix, 1) * weights.OpeningStandoffJitter;
            if (role == PvpOpeningRole.Away && secondsSinceSight < weights.OpeningAwaySeconds)
                return own - toward * weights.OpeningAwayDistance + across * (side * weights.OpeningAwayDistance * 0.6f);
            if (role == PvpOpeningRole.Behind)
            {
                // Its row slot, a little wider than it was, with a depth of its own.
                float wide = lateral * 1.25f + Spread(mix, 2) * weights.OpeningStandoffJitter * 0.5f;
                return enemy - toward * standoff + across * wide;
            }
            // A point on the circle round the enemy, off the line of approach.
            float angle = (weights.OpeningFlankDegrees + Spread(mix, 3) * 12f) * MathF.PI / 180f;
            return enemy + Turned(-toward, -side * angle) * standoff;
        }

        /// <summary>
        /// A fighter's place, from its row slot: not in a line with the others, but some units short
        /// of it and to one side, so that the front is not a wall of eight and none stands alone.
        /// </summary>
        public static Vector2 FighterPlace(Vector2 slot, Vector2 enemy, Vector2 own, uint mix, PvpPositionWeights weights)
        {
            Vector2 toward = enemy - own;
            if (toward.LengthSquared() < 1)
                return slot;
            toward = Vector2.Normalize(toward);
            var across = new Vector2(-toward.Y, toward.X);
            float shortBy = (Spread(mix, 4) + 1f) * 0.5f * weights.OpeningFighterStagger;
            return slot - toward * shortBy + across * (Spread(mix, 5) * weights.OpeningStandoffJitter * 0.4f);
        }

        /// <summary>Whether the move away is over for a member that took it (it comes back at that moment).</summary>
        public static bool AwayIsOver(PvpOpeningRole role, double secondsSinceSight, PvpPositionWeights weights) =>
            role == PvpOpeningRole.Away && secondsSinceSight >= weights.OpeningAwaySeconds;
    }
}
