using Godot;

public partial class Player : CharacterBody2D
{
  [Export] public CompoundState GeneralState;
  [Export] public CompoundState EquipState;
  [Export] public SoundEffectPlayerComponent SfxPlayer;
  [Export] public AnimationPlayer AnimPlayer;
  [Export] public HealthComponent Health;
  [Export] public VelocityComponent PlayerVelocityComponent;
  [Export] public InteractorComponent Interactor;

  public override void _Ready()
  {
    Health.Damaged += (int amount) =>
    {
      SfxPlayer.PlaySoundEffect("damaged");
      if (AnimPlayer != null && AnimPlayer.HasAnimation("hit")) AnimPlayer.Play("hit");
    };
    Health.Dead += () => GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
  }

  public void EquippedItemStateInput(InputEvent @event)
  {
    if (EquipState.ActiveState is EquipItemState itemState)
    {
      var isGun = itemState.Item is Shotgun;
      var isReloading = isGun && ((Shotgun)itemState.Item).Reloading;
      if (@event.IsActionPressed("primary_action") && !isReloading)
      {
        GD.Print("SHOOTING");
        itemState.Item.Use();
        GeneralState.ChangeState("Action");
      }
      else if (@event.IsActionPressed("reload") && isGun && !isReloading)
        ((Shotgun)itemState.Item).Reload();
    }
  }

  public void MoveStateInput(InputEvent @event)
  {
    if (@event.IsActionPressed("switch_weapon"))
    {
      var nextWeapon = EquipState.ActiveState.Name == "AxeState" ? "ShotgunState" : "AxeState";
      EquipState.ChangeState(nextWeapon);
    }
  }

  public void MoveStatePhysicsProcess(double delta)
  {
    var interactables = Interactor.GetInteractables();
    if (interactables.Count > 0 && Input.IsActionJustPressed("interact"))
    {
      interactables[0].Interact(Interactor);
    }

    Vector2 velocity = Velocity;

    Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
    PlayerVelocityComponent.Direction = direction;
    PlayerVelocityComponent.MaxSpeedCoefficient = Input.IsActionPressed("run") ? 2.0f : 1.0f;
    PlayerVelocityComponent.UpdateVelocity();
    AnimPlayer?.Play(PlayerVelocityComponent.Velocity.IsZeroApprox() ? "idle" : "walk");

    var mousePos = GetGlobalMousePosition();
    LookAt(mousePos);

    Velocity = PlayerVelocityComponent.Velocity;
    MoveAndSlide();
  }

  public async void ActionEnter()
  {
    await ToSignal(AnimPlayer, AnimationPlayer.SignalName.AnimationFinished);
    GeneralState.ChangeState("Move");
  }
}
