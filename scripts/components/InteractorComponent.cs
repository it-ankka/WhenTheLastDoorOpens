using Godot;
using Godot.Collections;

[GlobalClass]
public partial class InteractorComponent : Area2D
{
    [Signal] public delegate void InteractableEnteredEventHandler(InteractableComponent interactable);
    [Signal] public delegate void InteractableExitedEventHandler(InteractableComponent interactable);

    public override void _Ready()
    {
        AreaEntered += (area) =>
        {
            if (area is InteractableComponent interactor)
                EmitSignal(SignalName.InteractableEntered, interactor);
        };
        AreaExited += (area) =>
        {
            if (area is InteractableComponent interactor)
                EmitSignal(SignalName.InteractableExited, interactor);
        };
    }

    public Array<InteractableComponent> GetInteractables()
    {
        var areas = GetOverlappingAreas();
        var interactables = new Array<InteractableComponent>();
        foreach (var area in areas)
        {
            if (area is InteractableComponent interactable)
                interactables.Add(interactable);
        }

        return interactables;
    }
}
