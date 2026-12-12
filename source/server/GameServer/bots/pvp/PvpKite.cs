using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace DOL.GS
{
    /// <summary>
    /// Part of <see cref="PvpWeights"/>: how a group gives ground as one (docs/PVP-8V8-ROADMAP.md,
    /// M12). The owner, 2026-11-24, after an elite eight had lost to two bad groups where it
    /// stood: "individually, the bots are OK for now. I guess it's time to work on the group
    /// reaction, awareness and cohesion." That eight had counted sixteen enemies, had been under
    /// the order Extend for 96 of 210 seconds, and was never more than 2,200 units from where the
    /// fight began: Extend moved its healers and casters a little farther from a fighter, each
    /// for itself, and moved the group nowhere.
    /// </summary>
    public sealed class PvpKiteWeights
    {
        /// <summary>False: no group falls back as one by its own choice.</summary>
        public bool Enabled { get; set; } = true;
        /// <summary>
        /// A group has more on it than it can stand against when the enemies that aim at it are
        /// this many to a hundred of its own side (its living members and those of its realm
        /// fighting beside it). An even fight has five or six of the enemy's eight aiming at the
        /// group, the rest looking at their own; two groups on one have ten to twelve.
        /// </summary>
        public int OutnumberedPercent { get; set; } = 125;
        /// <summary>And it is pressed while this many free enemies are within <see cref="PressedWithin"/> of one of its healers and casters.</summary>
        public int PressedBy { get; set; } = 2;
        public int PressedWithin { get; set; } = 1_500;
        /// <summary>
        /// How far the group's place goes back at a time, and the least time from one leg to the
        /// next: the walk, and then a stand to work on whoever followed. First run at 700 units
        /// every 5.5 seconds (an evening of 36 teams, 2026-11-24): thirty kites that carried a
        /// group 500 to 4,000 units, and nothing gained by them. A group that fell back took 221
        /// damage a second against 239 for one that stood with as many on it, and dealt 66 against
        /// 94; fourteen of the sixteen enemies stayed within 2,500 units of it all the way, and an
        /// enemy fighter on it was 1,466 units from its nearest healer, well inside the reach of
        /// a heal. Everybody runs at the same speed, so short legs shake nobody off.
        /// </summary>
        public int Leg { get; set; } = 1_800;
        public int LegEveryMilliseconds { get; set; } = 14_000;
        /// <summary>
        /// A group of casters behind one shield fighter (<see cref="PvpLineupStyle.Casters"/>) does not wait until it has more on
        /// it than it can stand against: it falls back once this many free enemy fighters are within
        /// <see cref="CastersKiteWithin"/> of one of its healers and casters, and turns on whoever followed, as any group that
        /// falls back does. The owner, 2026-12-05: "If either realm pick more casters, they should have at least 1 peel fighter
        /// and kite a lot more to assist train which ever class is too close to them". The numbers are the assistant's. 0: it
        /// falls back as any other group.
        /// </summary>
        public int CastersKiteFrom { get; set; } = 2;
        public int CastersKiteWithin { get; set; } = 700;
        /// <summary>A leg starts from the group's place, or from where the group really is when it has dropped this far behind it.</summary>
        public int ArrivedWithin { get; set; } = 450;
        /// <summary>The kite stands this long after its last leg; then the group decides for itself again.</summary>
        public int StandsSeconds { get; set; } = 16;
        /// <summary>A healer or caster keeps the place it had in the group, but no farther than this from the group's place.</summary>
        public int PlaceRadius { get; set; } = 600;
        /// <summary>
        /// Healers and casters that stood bunched when the group began to fall back are opened this far from each other
        /// (PvpKite.Apart); an area mez reaches about 350. 0: each keeps the place it had, however near the others.
        /// The owner's group, 2026-12-11, jumped while it rested within 120 units of its place: "we kept extending, but
        /// everyone were almost stuck to each others, intead of taking space". In that fight a member's nearest
        /// groupmate was 178 units away at the median and within 150 for 42% of its seconds (349 and 17% in the fight
        /// before, begun from the road).
        /// </summary>
        public int MembersApart { get; set; } = 400;
        /// <summary>A member within this of its place has arrived.</summary>
        public int AtItsPlaceWithin { get; set; } = 150;
        /// <summary>The fighters stand this far on the enemy's side of the group's place, this far from each other.</summary>
        public int Screen { get; set; } = 300;
        public int ScreenSpacing { get; set; } = 250;
        /// <summary>
        /// The turn. The owner, 2026-11-24, told that an elite eight had fallen back from two bad
        /// groups and still lost: "The group should pull back, fighter included, and then handle
        /// whichever enemies is closer. My understanding is that the expert team fighter would be
        /// ready to take on the ones over extending before thier healer would be in range."
        /// Counted over the three evenings before (1,109 seconds of groups falling back): four
        /// enemy fighters were at the group's healers and casters at the middle, and for three
        /// seconds in ten such a fighter was more than 2,000 units from the nearest healer of its
        /// own; a fifth of the group's damage went to those, two fifths to enemies that had not
        /// come up at all, its own fighters were on nobody for a third of the time, and it took
        /// its next leg by the clock.
        ///
        /// An enemy that has followed the group and has no healer of its realm awake within this
        /// is out of reach of a heal: the group turns on it.
        /// </summary>
        public int HealReach { get; set; } = 2_000;
        /// <summary>A leg is walked once the middle of the healers and casters is within <see cref="ArrivedWithin"/> of the place, or after this long: then the group stands.</summary>
        public int WalkAtMostMilliseconds { get; set; } = 9_000;
        /// <summary>While it has somebody to turn on, the group does not take its next leg and its kite does not run out.</summary>
        public int StaysForPreyMilliseconds { get; set; } = 4_000;
        /// <summary>
        /// Standing after a leg, the group goes back again only when the pack itself has come up:
        /// when the free enemies within this of its healers and casters are too many for its side
        /// (<see cref="OutnumberedPercent"/>). Until then it fights those who came first. In the
        /// first evening with the turn (2026-11-24) the next leg was still taken when the enemies
        /// that aimed at the group, wherever they stood, were too many: 14 seconds after the
        /// last, about five of them standing, with two enemies killed in 23 kites and the
        /// group's fighters on nobody for 44% of the time.
        /// </summary>
        public int PackWithin { get; set; } = 2_000;
        /// <summary>A fighter goes for an enemy only within this of the middle of its healers and casters, wherever they have got to: for whoever followed.</summary>
        public int FightersReach { get; set; } = 1_500;
        /// <summary>And the group's kill target is called among the enemies within this of them.</summary>
        public int KillWithin { get; set; } = 1_500;
        /// <summary>With no open ground behind it the group stands for this long before it looks again.</summary>
        public int CorneredSeconds { get; set; } = 10;
        /// <summary>
        /// At the start of a leg a healer or caster with no enemy fighter on it within
        /// <see cref="CoverNotWithin"/> works from where it stands for this long before it follows:
        /// on whoever is on its groupmates. 0: everybody sets off at once.
        /// </summary>
        public int CoversMilliseconds { get; set; } = 3_000;
        public int CoverNotWithin { get; set; } = 600;

        /// <summary>
        /// Breaking off. A group that has lost (bots/pvp/PvpLost.cs, by who is left on each side;
        /// until 2026-12-06 half of it or fewer alive, or none of its healers, against half again
        /// its number) leaves: everybody runs, nobody fights. (Its last two against three times
        /// their number stand and fight: PvpPositionWeights.LastStand.)
        /// <para>
        /// In this many fights of a hundred that it loses; in the others it fights to its last. 0 turns it off.
        /// Drawn once for a fight. The first evening every group broke off that could (2026-11-24,
        /// 36 teams, 14 minutes): sixteen did, thirteen got away, and four teams were wiped where
        /// eighteen to twenty-two had been in the evenings before. A wipe is what a guild's
        /// record, its grudge and its logging off are counted in, and what the owner was told:
        /// "you would sometimes see a beaten group turn and run".
        /// </para>
        /// </summary>
        public int BreaksOffChancePercent { get; set; } = 35;
        /// <summary>It runs for a point this far off, picked anew this often.</summary>
        public int LeaveLeg { get; set; } = 2_500;
        public int LeaveLegEveryMilliseconds { get; set; } = 4_000;
        /// <summary>A team of bots follows a group that has broken off no farther than this from where it broke off.</summary>
        public int FollowedFor { get; set; } = 3_000;
        /// <summary>It has got away once no enemy team has been within this of it for <see cref="ClearSeconds"/>.</summary>
        public int ClearBeyond { get; set; } = 2_500;
        public int ClearSeconds { get; set; } = 3;
        /// <summary>After this long on the run it is away if nobody is at it, and turns to fight if somebody still is.</summary>
        public int LeavesAtMostSeconds { get; set; } = 45;
        /// <summary>
        /// A group that is away goes back to its start by being taken off the field, as a team
        /// does that cannot raise its dead. Not while a player's group is within this of it: a
        /// player sees a bot from 6,000 units (WorldMgr.VISIBILITY_DISTANCE), and would see four of them
        /// vanish. It runs on.
        /// </summary>
        public int NotGoneWithAPlayerWithin { get; set; } = 7_500;
    }

    /// <summary>An enemy that has followed a group which falls back, as the group sees it when it turns.</summary>
    /// <param name="FromItsHealer">How far it is from the nearest healer of its realm that is awake; very far when there is none.</param>
    public readonly record struct PvpFollower(int FromItsHealer, int HealthPercent, int FromTheBackLine, bool Asleep);

    /// <summary>
    /// The kite (docs/PVP-8V8-PLAYBOOK.md, section 3: "a retreat is one group moving one way, not
    /// eight paths"). The group has a place, which its caller moves back a leg at a time while
    /// the group has more on it than it can stand against; its healers and casters keep their
    /// places around it, its fighters stand between it and the enemy and take whoever follows.
    /// </summary>
    public static class PvpKite
    {
        /// <summary>True for a group with more enemies aiming at it than it can stand against (<see cref="PvpKiteWeights.OutnumberedPercent"/>).</summary>
        /// <param name="ownSide">Its living members and those of its realm fighting beside it.</param>
        /// <param name="onIt">The free enemies that aim at one of them.</param>
        public static bool Outnumbered(int ownSide, int onIt, PvpKiteWeights weights) =>
            weights.Enabled && ownSide > 0 && onIt * 100 >= ownSide * Math.Max(100, weights.OutnumberedPercent);

        /// <summary>True for a group of casters with enemy fighters among its healers and casters (<see cref="PvpKiteWeights.CastersKiteFrom"/>): it gives ground whatever the numbers.</summary>
        public static bool CastersGiveGround(PvpLineupStyle? style, int fightersOnItsBackLine, PvpKiteWeights weights) =>
            weights.Enabled && style == PvpLineupStyle.Casters && weights.CastersKiteFrom > 0 && fightersOnItsBackLine >= weights.CastersKiteFrom;

        /// <summary>
        /// Whether the group's place goes back another leg now. The first leg is taken once the
        /// group has been outnumbered and pressed for as long as its caller takes to call it
        /// (PvpHumanWeights.KiteCalledAfterMinMilliseconds); the next ones as long as it still is.
        /// </summary>
        /// <param name="hasSomebodyToTurnOn">An enemy has followed it out of its healers' reach (<see cref="Prey"/>): it stays and kills that one first.</param>
        public static bool TakesLeg(bool outnumbered, int pressedBy, long millisecondsOutnumberedAndPressed, int calledAfterMilliseconds,
            bool kiting, long millisecondsSinceItsLastLeg, PvpKiteWeights weights, bool hasSomebodyToTurnOn = false) =>
            weights.Enabled && outnumbered && pressedBy >= weights.PressedBy && !(kiting && hasSomebodyToTurnOn) &&
            (kiting || millisecondsOutnumberedAndPressed >= calledAfterMilliseconds) &&
            millisecondsSinceItsLastLeg >= weights.LegEveryMilliseconds;

        private static Vector2 Turned(Vector2 way, double degrees)
        {
            double angle = degrees * Math.PI / 180;
            float cos = (float)Math.Cos(angle), sin = (float)Math.Sin(angle);
            return new Vector2(way.X * cos - way.Y * sin, way.X * sin + way.Y * cos);
        }

        /// <summary>
        /// The ways the group may fall back, best first, each of length one: straight away from
        /// the enemy, then 30, 60 and 90 degrees to either side, the side nearer its home first.
        /// A group that is already falling back keeps near the way it was going, so that it does
        /// not turn at every leg. Empty when the enemy stands where the group does.
        /// </summary>
        /// <param name="away">From the middle of the enemy to the middle of the group.</param>
        /// <param name="before">The way of its last leg; zero for the first.</param>
        /// <param name="towardHome">From the group to where it came into the zone; zero when it has no such place.</param>
        public static List<Vector2> Ways(Vector2 away, Vector2 before, Vector2 towardHome)
        {
            if (away.LengthSquared() < 1)
                return [];
            Vector2 straight = Vector2.Normalize(away);
            if (before.LengthSquared() > 0.01f && Vector2.Dot(Vector2.Normalize(before), straight) > -0.1f)
                straight = Vector2.Normalize(Vector2.Normalize(before) + straight);
            var ways = new List<Vector2> { straight };
            Vector2 home = towardHome.LengthSquared() < 1 ? default : Vector2.Normalize(towardHome);
            foreach (int degrees in new[] { 30, 60, 90 })
            {
                Vector2 left = Turned(straight, degrees), right = Turned(straight, -degrees);
                if (Vector2.Dot(right, home) > Vector2.Dot(left, home))
                    (left, right) = (right, left);
                ways.Add(left);
                ways.Add(right);
            }
            return ways;
        }

        /// <summary>
        /// Whom a group that has fallen back turns on: of the enemies that have followed it, one
        /// that is awake and out of the reach of its own healers; the one it is on already while
        /// that still holds, else the most hurt, else the nearest. -1 when all who followed can be
        /// healed: then the group calls its target as it always does.
        /// </summary>
        public static int Prey(IReadOnlyList<PvpFollower> followers, int current, PvpKiteWeights weights)
        {
            bool Open(PvpFollower follower) => !follower.Asleep && follower.FromItsHealer > weights.HealReach;
            if (current >= 0 && current < followers.Count && Open(followers[current]))
                return current;
            int best = -1;
            for (int id = 0; id < followers.Count; id++)
            {
                if (Open(followers[id]) && (best < 0 || followers[id].HealthPercent < followers[best].HealthPercent ||
                                            followers[id].HealthPercent == followers[best].HealthPercent && followers[id].FromTheBackLine < followers[best].FromTheBackLine))
                    best = id;
            }
            return best;
        }

        /// <summary>Whether a leg is walked and the group stands: its healers and casters have arrived, or have had the time to.</summary>
        public static bool Stands(float middleFromThePlace, long millisecondsSinceTheLeg, PvpKiteWeights weights) =>
            middleFromThePlace <= weights.ArrivedWithin || millisecondsSinceTheLeg >= weights.WalkAtMostMilliseconds;

        /// <summary>
        /// The places of a group's healers and casters about the place it falls back to. Where each is at least
        /// <paramref name="apart"/> from the others they are kept; where some stood bunched all of them are set round
        /// the place, neighbours that far from each other, each on the side it stood on, no farther than the radius.
        /// </summary>
        public static List<Vector2> Apart(IReadOnlyList<Vector2> offsets, int apart, int radius)
        {
            var kept = offsets.ToList();
            if (apart <= 0 || kept.Count < 2)
                return kept;
            bool bunched = false;
            for (int one = 0; one < kept.Count && !bunched; one++)
                for (int other = one + 1; other < kept.Count && !bunched; other++)
                    bunched = Vector2.Distance(kept[one], kept[other]) < apart;
            if (!bunched)
                return kept;
            // The ring on which neighbours are that far apart; inside the radius, so with many members a little nearer.
            float ring = Math.Min(radius, (float)(apart / (2 * Math.Sin(Math.PI / kept.Count))));
            List<int> order = Enumerable.Range(0, kept.Count).OrderBy(index => Math.Atan2(kept[index].Y, kept[index].X)).ThenBy(index => index).ToList();
            // Turned so that the first of them stays on its own bearing.
            double turn = kept[order[0]].LengthSquared() < 1 ? 0 : Math.Atan2(kept[order[0]].Y, kept[order[0]].X);
            for (int slot = 0; slot < order.Count; slot++)
            {
                double angle = turn + Math.PI * 2 * slot / order.Count;
                kept[order[slot]] = new Vector2((float)Math.Cos(angle) * ring, (float)Math.Sin(angle) * ring);
            }
            return kept;
        }

        /// <summary>Where a healer or caster stands from the group's place: where it stood from the middle of them, no farther than the radius.</summary>
        public static Vector2 Offset(Vector2 member, Vector2 middle, int radius)
        {
            Vector2 from = member - middle;
            float length = from.Length();
            return length <= radius || length < 1 ? from : from / length * radius;
        }

        /// <summary>Where the fighter with this number of <paramref name="count"/> stands: in a row across the way, on the enemy's side of the place.</summary>
        public static Vector2 ScreenPlace(Vector2 place, Vector2 way, int index, int count, PvpKiteWeights weights)
        {
            var across = new Vector2(-way.Y, way.X);
            return place - way * weights.Screen + across * ((index - (count - 1) / 2f) * weights.ScreenSpacing);
        }

        /// <summary>
        /// True for a group that has lost and leaves (<see cref="PvpKiteWeights.BreaksOffChancePercent"/>).
        /// The owner, 2026-11-24, asked what breaking off meant; told that the bots never do it
        /// (the last four of an elite eight had fought sixteen for a hundred seconds until all
        /// were dead), agreed to it with the rest of the plan.
        /// </summary>
        /// <param name="lost">Its fight is lost (<see cref="PvpLost.Is"/>).</param>
        /// <param name="draw">The fight's number from 0 to 99 (<see cref="PvpKiteWeights.BreaksOffChancePercent"/>).</param>
        public static bool BreaksOff(bool lost, PvpKiteWeights weights, int draw = 0) =>
            weights.Enabled && lost && draw < weights.BreaksOffChancePercent;

        /// <summary>
        /// The way a group that has broken off runs. Once it runs it keeps its way: the first
        /// evening it could leave (2026-11-24) one group ran west, north and south by turns for 45
        /// seconds and got 950 units, because its way was taken anew every four seconds from where
        /// the enemy stood, and the enemy stood all round it. It sets off to the side with the
        /// fewest enemies (<see cref="AwayFrom"/>), or toward its start when no side is better
        /// than another. (Kept, its way has the length of a way and not of one unit: in the
        /// second evening a group ran its first 2,500 units and then stood where it was until it
        /// was dead, because <see cref="Ways"/> takes anything shorter than one unit for no way.)
        /// </summary>
        /// <param name="before">The way it is running; zero when it sets off.</param>
        public static Vector2 RunsAway(Vector2 fromTheEnemy, Vector2 before, Vector2 towardHome) =>
            before.LengthSquared() > 0.01f ? Vector2.Normalize(before) * 1_000
            : fromTheEnemy.LengthSquared() >= 1 ? fromTheEnemy
            : towardHome;

        /// <summary>
        /// The side with the fewest enemies, as a way a thousand units long: each enemy pushes the
        /// group straight away from itself, a near one harder than a far one (by the square of its
        /// distance). Away from the middle of them is no way when they stand all round: the
        /// middle of them is then where the group is, and in the second evening a group that took
        /// its start for the way instead ran south through two enemy groups. Zero when the pushes
        /// cancel out or there is no enemy.
        /// </summary>
        public static Vector2 AwayFrom(Vector2 self, IReadOnlyList<Vector2> enemies)
        {
            Vector2 push = Vector2.Zero;
            foreach (Vector2 enemy in enemies)
            {
                Vector2 from = self - enemy;
                float distance = Math.Max(100, from.Length());
                if (from.LengthSquared() >= 1)
                    push += Vector2.Normalize(from) * (1_000_000f / (distance * distance));
            }
            return push.Length() < 0.5f ? Vector2.Zero : Vector2.Normalize(push) * 1_000;
        }

        /// <summary>A fight is no longer clean for a team that keeps its fights clean: a second enemy group is in it.</summary>
        public static bool FightIsDirty(int enemyGroupsItFights) => enemyGroupsItFights >= 2;

        /// <summary>A team of bots still follows a group that has broken off: it has not got this far from where it broke off.</summary>
        public static bool Followed(double fromWhereItBrokeOff, PvpKiteWeights weights) => fromWhereItBrokeOff <= weights.FollowedFor;

        /// <summary>A group on the run has got away: no enemy team has been near it for a moment.</summary>
        public static bool GotAway(double secondsWithNoEnemyTeamNear, PvpKiteWeights weights) => secondsWithNoEnemyTeamNear >= weights.ClearSeconds;

        /// <summary>Whether a group on the run is taken off the field now, to form up again at its start: it is away, and no player is near enough to see it go.</summary>
        public static bool FormsUpAgain(bool away, bool aPlayerIsInSight) => away && !aPlayerIsInSight;

        /// <summary>It has run long enough: away, if nobody is at it; else it turns and fights.</summary>
        public static bool RunIsOver(double secondsOnTheRun, PvpKiteWeights weights) => secondsOnTheRun >= weights.LeavesAtMostSeconds;

        /// <summary>A fighter of a group that falls back goes for this enemy: it is near enough to the group's healers and casters.</summary>
        public static bool FighterTakes(float enemyFromItsBackLine, PvpKiteWeights weights) => enemyFromItsBackLine <= weights.FightersReach;
    }
}
