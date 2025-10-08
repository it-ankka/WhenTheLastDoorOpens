using Godot;

public partial class Door : Node2D
{
  [Export] public PinJoint2D PinJoint;
  [Export] public InteractableComponent Interactable;
  [Export] public RigidBody2D Body;
  [Export] public bool Open = false;
  [Export(PropertyHint.Range, "0.0, 1000.0, 0.01, or_greater, hide_slider")]
  public float DoorOpenForce = 100;
  [Export(PropertyHint.Range, "0,180,radians_as_degrees")] public float MaxRotation = Mathf.DegToRad(135);

  // Called when the node enters the scene tree for the first time.
  public override void _Ready()
  {
    Interactable.Interacted += ToggleDoor;
    PinJoint.AngularLimitLower = -MaxRotation;
    PinJoint.AngularLimitUpper = MaxRotation;
    Body.SetCollisionLayerValue(1, !Open);
    Body.Freeze = !Open;
  }


  public void ToggleDoor(InteractorComponent interactor)
  {
    Open = !Open;
    Body.SetCollisionLayerValue(1, !Open);
    Body.Freeze = !Open;
    Body.Position = Vector2.Zero;
    if (!Open)
    {
      Body.Rotation = 0;
    }
    else
    {
      Body.ApplyImpulse(interactor.GlobalPosition.DirectionTo(Body.GlobalPosition) * DoorOpenForce);
    };
  }
}
