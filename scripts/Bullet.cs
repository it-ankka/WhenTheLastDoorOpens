using Godot;

public partial class Bullet : Node2D
{
  [Export] public HitboxComponent Hitbox;
  [Export] public Sprite2D Sprite;
  [Export] public RayCast2D Ray;

  [Export] public float Speed = 2000;
  [Export] public float FadeTime = 1.0f;
  public Vector2 Direction = Vector2.Left;
  Vector2 StartPos = Vector2.Zero;
  bool Destroyed = false;
  // Called when the node enters the scene tree for the first time.
  public override void _Ready()
  {
    StartPos = GlobalPosition;
    Hitbox.HitboxHit += (_amount) => Destroy();
  }

  public override void _PhysicsProcess(double delta)
  {
    if (Destroyed) return;

    if (Ray.IsColliding())
    {
      var coll = Ray.GetCollider();
      var collPoint = Ray.GetCollisionPoint();
      GlobalPosition = collPoint;
      if (coll is HurtboxComponent hurtbox)
        hurtbox.Activate(Hitbox.HealthChangeAmount);
      Destroy();
      return;
    }

    var movement = Direction.Normalized() * Speed * (float)delta;
    Ray.Position = -movement;
    Ray.TargetPosition = movement;
    GlobalPosition += movement;
  }

  public void Destroy()
  {
    Destroyed = true;
    Sprite.Visible = false;
    Hitbox.SetDeferred("monitoring", false);
    Hitbox.SetDeferred("monitorable", false);
    var tween = GetTree().CreateTween();
    tween.TweenProperty(this, "modulate:a", 0, FadeTime);
    tween.Finished += () => QueueFree();
  }
}
