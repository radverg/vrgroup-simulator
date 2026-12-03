using Net.Protocols.SSP;

namespace SimpleSimulator;

public class SimulatedEntity
{
    private readonly string _marking;
    private Vec3 _velocity;

    public uint EntityId { get; private init; }
    public Vec3 Position
    {
        get;
        // Requirements say position Z should be 0, encapsulate that rule here
        private set => field = value with {Z = 0};
    }

    public bool IsMoving => !_velocity.IsZero;

    public SimulatedEntity(uint entityId, 
        string marking,
        Vec3 initialPosition = default, 
        Vec3 initialVelocity = default)
    {
        EntityId = entityId;
        Position = initialPosition;
        _marking = marking;
        _velocity = initialVelocity;
    }


    public void Update(TimeSpan deltaTime)
    {
        Position = Position.MoveBy(_velocity, deltaTime);
    }
    
    /// <summary>
    /// Requirement: randomly pick one velocity component (x or y) and change it to a random value from -1 to 1
    /// </summary>
    /// <param name="random"></param>
    public void AssumeRandomVelocity(Random random)
    {
        var randVelocity = random.NextDouble() * 2 - 1; // random value from -1 to 1
        var randAxis = random.Next(2); // 0 for x, 1 for y
        
        _velocity = randAxis switch
        {
            0 => _velocity with { X = randVelocity },
            1 => _velocity with { Y = randVelocity },
            _ => throw new InvalidOperationException()
        };
    }
    
    public void ChangeVelocityBy(Vec3 deltaVelocity)
    {
        _velocity = new Vec3(
            Math.Clamp(_velocity.X + deltaVelocity.X, -1, 1),
            Math.Clamp(_velocity.Y + deltaVelocity.Y, -1, 1),
            Math.Clamp(_velocity.Z + deltaVelocity.Z, -1, 1)
        );
    }
    
    public void Stop()
    {
        _velocity = new Vec3(0, 0, 0);
    }
    
    public EntityStateUpdate GetStateUpdate(uint simhostNumber)
    {
        return new EntityStateUpdate
        {
            EntityId = new SimulationAddressRecord()
            {
                EntityNumber = EntityId,
                SimhostNumber = simhostNumber
            },
            
            EntityPosition = Position.ToSspRecord(),
            Marking = _marking,
            EntityVelocity = _velocity.ToSspRecord(),
            IsActive = EntityIsActive.Active,
            IsMoving = _velocity.IsZero ? EntityIsMoving.Stationary : EntityIsMoving.Moving
        };
    }
}