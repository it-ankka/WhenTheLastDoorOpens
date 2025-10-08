using Godot;

[GlobalClass]
public partial class VelocityComponent : Node
{
  [Export]
  public Vector2 Velocity { get; private set; } = Vector2.Zero;
  public Vector2 Direction { get; set; } = Vector2.Zero;

  [Export(PropertyHint.Range, "0.0, 1000.0, 0.01, or_greater, hide_slider")]
  public float MaxSpeed = 300.0f;

  [Export(PropertyHint.Range, "0.0, 10.0, 0.01, or_greater, hide_slider")]
  public float MaxSpeedCoefficient = 1.0f;

  [Export(PropertyHint.Range, "0.0, 1.0")]
  public float AccelerationCoefficient { get; private set; } = 1.0f;

  [Export(PropertyHint.Range, "0.0, 1.0")]
  public float DecelerationCoefficient { get; private set; } = 1.0f;

  public void UpdateVelocity()
  {
    if (!Direction.IsZeroApprox())
      _Accelerate();
    else
      _Decelerate();
  }

  private void _Accelerate()
  {
    var accelerationRate = MaxSpeed * AccelerationCoefficient;
    var targetVelocity = Direction.Normalized() * MaxSpeed * MaxSpeedCoefficient;
    Velocity = Velocity.MoveToward(targetVelocity, accelerationRate);
  }

  private void _Decelerate()
  {
    var decelerationRate = MaxSpeed * DecelerationCoefficient;
    Velocity = Velocity.MoveToward(Vector2.Zero, decelerationRate);
  }
}
