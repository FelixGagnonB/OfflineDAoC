using System;
using System.Collections.Generic;
using System.Numerics;

namespace DOL.GS
{
    /// <summary>
    /// How much of a leg between two points of a frontier map is water (docs/PVP-8V8-ROADMAP.md, M13.66 follows). The owner,
    /// 2026-11-30: bots in water move at half their speed (<see cref="PvpWater"/>), the player's character slower still, so a
    /// leg that crosses a lake splits the group from its player; "I'd prefer if we could rework the legs to stay out of water".
    /// This walks the leg as a team does (the usual filters, which let a path swim) and again with water left out, and says
    /// how much of each is water. Read-only: nothing in the world changes.
    /// </summary>
    public static class PvpLegWater
    {
        /// <summary>Every path polygon but the disabled ones and the water ones.</summary>
        public static readonly EDtPolyFlags[] DryFilters = [EDtPolyFlags.All ^ EDtPolyFlags.Disabled, EDtPolyFlags.Swim];

        /// <summary>How far apart along a path the ground is looked at for water.</summary>
        public const int SampleEvery = 100;

        /// <summary>The share of a path (0 to 1) that is water, by samples; 0 for none.</summary>
        public static double Share(int wet, int samples) => samples <= 0 ? 0 : (double)wet / samples;

        /// <summary>The longest run of wet samples, in units: how wide the water to cross is.</summary>
        public static int LongestRun(IReadOnlyList<bool> wet)
        {
            int longest = 0, run = 0;
            foreach (bool inWater in wet)
            {
                run = inWater ? run + 1 : 0;
                longest = Math.Max(longest, run);
            }
            return longest * SampleEvery;
        }

        public static object Check(ushort regionId, int x1, int y1, int x2, int y2)
        {
            Region region = WorldMgr.GetRegion(regionId) ?? throw new ArgumentException($"No region {regionId}.");
            Zone zone = region.GetZone(x1, y1) ?? throw new ArgumentException($"No zone at {x1},{y1}.");
            Zone zoneEnd = region.GetZone(x2, y2) ?? throw new ArgumentException($"No zone at {x2},{y2}.");
            var nav = PathfindingProvider.Instance;
            Vector3? Ground(Zone at, int x, int y) =>
                nav.GetFloorBeneath(at, new Vector3(x, y, 20_000), 20_000, nav.DefaultFilters) is { } floor && floor.Z < 19_999
                    ? floor : nav.GetClosestPoint(at, new Vector3(x, y, 5_000), 512, 512, 20_000, nav.DefaultFilters);
            Vector3? start = Ground(zone, x1, y1), end = Ground(zoneEnd, x2, y2);
            if (start == null || end == null)
                return new { Reached = false, Why = start == null ? "no ground at the first point" : "no ground at the second point" };
            return new
            {
                Reached = true,
                Straight = (int)Vector2.Distance(new Vector2(x1, y1), new Vector2(x2, y2)),
                Usual = Walk(region, zone, start.Value, end.Value, nav.DefaultFilters),
                Dry = Walk(region, zone, start.Value, end.Value, DryFilters),
            };
        }

        private static object Walk(Region region, Zone zone, Vector3 start, Vector3 end, EDtPolyFlags[] filters)
        {
            var nav = PathfindingProvider.Instance;
            var points = new List<Vector3> { start };
            Vector3 at = start;
            Span<WrappedPathfindingNode> nodes = stackalloc WrappedPathfindingNode[256];
            string status = null;
            for (int hops = 0; hops < 80 && Vector3.Distance(at, end) > 150; hops++)
            {
                PathfindingResult result = nav.GetPathStraight(zone, at, end, filters, nodes);
                status = result.Status.ToString();
                if (result.NodeCount <= 0 || result.Status is PathfindingStatus.NoPathFound or PathfindingStatus.NavmeshUnavailable or PathfindingStatus.NotSet)
                    break;
                Vector3 before = at;
                for (int i = 0; i < Math.Min(result.NodeCount, nodes.Length); i++)
                {
                    at = nodes[i].Position;
                    points.Add(at);
                }
                if (Vector3.Distance(before, at) < 1)
                    break;
            }
            bool reached = Vector3.Distance(at, end) <= 150;
            double length = 0;
            var wet = new List<bool>();
            for (int i = 1; i < points.Count; i++)
            {
                Vector3 from = points[i - 1], to = points[i];
                double step = Vector3.Distance(from, to);
                length += step;
                int pieces = Math.Max(1, (int)(step / SampleEvery));
                for (int piece = 0; piece < pieces; piece++)
                {
                    Vector3 sample = Vector3.Lerp(from, to, (piece + 0.5f) / pieces);
                    Zone here = region.GetZone((int)sample.X, (int)sample.Y) ?? zone;
                    (float? floor, float? water) = PvpWater.Under(here, sample);
                    wet.Add(PvpWater.IsOn(floor, water));
                }
            }
            int wetSamples = 0;
            foreach (bool inWater in wet)
                if (inWater)
                    wetSamples++;
            return new
            {
                Reached = reached, Status = status, Length = (int)length, Corners = points.Count - 1,
                WaterShare = Math.Round(Share(wetSamples, wet.Count), 3), WaterSamples = wetSamples, LongestWater = LongestRun(wet),
            };
        }
    }
}
