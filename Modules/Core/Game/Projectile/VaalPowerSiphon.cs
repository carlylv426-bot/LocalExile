using GameServer.Core.Projectiles;

public static partial class Game
{
    const string VaalPowerSiphonEffect = "VaalPowerSiphon";

    static ProjectileUse? AimVaalPowerSiphon(Player player, ProjectileUse use, (int X, int Y)? centre = null)
    {
        double now = ProjectileWorldTime(player);
        var origin = centre ?? player.Walk.Position(now);
        double range = use.Profile.Range;
        if ((use.Aim - use.Origin).Length == 0)
            use = use with { Aim = use.Origin + new ProjectileVector(1, 0) };
        var forward = use.Aim - use.Origin;
        double along = Math.Atan2(forward.Y, forward.X);
        var directions = player.Area.MonstersNear(origin, (int)Math.Ceiling(range))
            .Where(e => e.Value is { Hostile: true, Dead: false, Life: > 0, OwnerId: null, WorldHidden: false })
            .Select(e => (e.Key, At: e.Value.Walk.Position(now)))
            .Where(e => Dist(e.At, origin) <= range)
            .OrderBy(e => e.Key)
            .Take(256)
            .Select(e => ProjectileSession.Vector(e.At) - use.Origin)
            .Select(ray => Math.Atan2(ray.Y, ray.X) - along)
            .ToArray();
        if (directions.Length == 0) return null;
        return use with
        {
            Profile = use.Profile with
            {
                Count = directions.Length,
                NativeVolley = new() { Angles = directions },
                ParallelOrigins = null,
            },
        };
    }
}
