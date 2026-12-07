using Net.Protocols.SSP;

namespace SimpleSimulator;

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
    public static Vec3 Zero => new(0, 0, 0);
    
    // Axes per requirements: positive X - front, positive Y - right, positive Z - up.
    // Up/Down cursor keys move along X, Left/Right along Y.
    public static Vec3 Left => new(0, -1, 0);
    public static Vec3 Right => new(0, 1, 0);
    public static Vec3 Up => new(1, 0, 0);
    public static Vec3 Down => new(-1, 0, 0);
};
    
    