using Godot;

public partial class Enemy : CharacterBody2D
{
  [Export] public CompoundState EnemyState { get; private set; }
  [Export] public HealthComponent Health { get; private set; }
  [Export] public AnimationPlayer AnimPlayer { get; private set; }
  [Export] public HitshapeComponent Hitshape { get; private set; }
  [Export] public VelocityComponent EnemyVelocityComponent { get; private set; }
  [Export] public DetectionComponent Detection { get; private set; }
  [Export] public NavigationAgent2D NavAgent { get; private set; }
  [Export] public SoundEffectPlayerComponent SfxPlayer { get; private set; }

  [Export] public int WanderRange = 300;
  [Export] public float TurnSpeed = 3.0f;

  bool Attacking = false;

  public override void _Ready()
  {
    GD.Randomize();
    Health.Damaged += (int amount) =>
    {
      if (AnimPlayer != null && AnimPlayer.HasAnimation("hit")) AnimPlayer.Play("hit");
    };
    Health.Dead += () => { EnemyState.ChangeState("Dead"); };
  }


  void Navigate(double delta)
  {
    var dir = GlobalPosition.DirectionTo(NavAgent.GetNextPathPosition());
    EnemyVelocityComponent.Direction = dir;
    Rotation = Mathf.LerpAngle(Rotation, dir.Angle(), (float)delta * TurnSpeed);

    EnemyVelocityComponent.UpdateVelocity();

    Velocity = EnemyVelocityComponent.Velocity;
  }

  public void FollowEnter()
  {
    if (!SfxPlayer.Playing)
      SfxPlayer.PlaySoundEffect("scream");
  }

  public void FollowPhysicsProcess(double delta)
  {
    var detected = Detection.GetDetected();
    if (detected.Count > 0)
    {
      Vector2 direction = Vector2.Zero;
      var playerPos = detected[0].GlobalPosition;
      NavAgent.TargetPosition = playerPos;

      var nearPlayer = GlobalPosition.DistanceTo(playerPos) < 100;
      if (nearPlayer)
      {
        EnemyState.ChangeState("Attack");
        LookAt(playerPos);
        return;
      }
    }
    else if (!NavAgent.IsTargetReachable() || NavAgent.IsTargetReached() || !NavAgent.TargetPosition.IsZeroApprox())
    {
      EnemyState.ChangeState("Patrol");
      return;
    }

    Navigate(delta);
    MoveAndSlide();
  }

  public void PatrolPhysicsProcess(double delta)
  {
    if (Detection.GetDetected().Count > 0)
    {
      EnemyState.ChangeState("Follow");
      return;
    }

    if (NavAgent.TargetPosition.IsZeroApprox() || !NavAgent.IsTargetReachable() || NavAgent.IsTargetReached())
    {
      var rndPos = GlobalPosition + new Vector2(GD.RandRange(-WanderRange, WanderRange), GD.RandRange(-WanderRange, WanderRange));
      NavAgent.TargetPosition = NavigationServer2D.MapGetClosestPoint(NavAgent.GetNavigationMap(), rndPos);
    }

    Navigate(delta);
    MoveAndSlide();
  }

  async void AttackEnter()
  {
    AnimPlayer.Play("attack");
    await ToSignal(AnimPlayer, AnimationPlayer.SignalName.AnimationFinished);
    EnemyState.Back();
  }

  async void DeadEnter()
  {
    Velocity = Vector2.Zero;
    if (AnimPlayer == null || !AnimPlayer.HasAnimation("dead"))
    {
      QueueFree();
      return;
    }
    AnimPlayer.Play("dead");
    await ToSignal(AnimPlayer, AnimationPlayer.SignalName.AnimationFinished);
    QueueFree();
  }
}
