using Godot;

[GlobalClass]
public partial class InteractableComponent : Area2D
{
  [Export] public string Prompt = "[E] Interact";
  [Signal] public delegate void InteractedEventHandler(InteractorComponent interactor);
  [Signal] public delegate void InteractorEnteredEventHandler(InteractorComponent interactor);
  [Signal] public delegate void InteractorExitedEventHandler(InteractorComponent interactor);

  public override void _Ready()
  {
    AreaEntered += (area) =>
    {
      if (area is InteractorComponent interactor)
      {
        EmitSignal(SignalName.InteractorEntered, interactor);
      }
    };
    AreaExited += (area) =>
    {
      if (area is InteractorComponent interactor)
      {
        EmitSignal(SignalName.InteractorExited, interactor);
      }
    };
  }

  public void Interact(InteractorComponent interactor)
  {
    EmitSignal(SignalName.Interacted, interactor);
  }
}
