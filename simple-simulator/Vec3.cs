using Net.Protocols.SSP;

namespace simple_simulator;

public readonly record struct Vec3(
    double X,
    double Y,
    double Z
)
{
    
    public Vec3 MoveBy(Vec3 velocity, TimeSpan deltaTime) =>
        new(
            X + velocity.X * deltaTime.TotalSeconds,
            Y + velocity.Y * deltaTime.TotalSeconds,
            Z + velocity.Z * deltaTime.TotalSeconds
        );

    public VectorRecord ToSspRecord() =>
        new()
        {
            X = X,
            Y = Y,
            Z = Z
        };

    public bool IsZero => X == 0 && Y == 0 && Z == 0;
    
    public static Vec3 Left => new(-1, 0, 0);
    public static Vec3 Right => new(1, 0, 0);
    public static Vec3 Up => new(0, 1, 0);
    public static Vec3 Down => new(0, -1, 0);
};
    
    