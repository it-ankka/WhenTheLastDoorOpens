using Godot;

public partial class EquipItem : Node2D
{
  [Export] public AnimationPlayer AnimPlayer { get; private set; }

  public virtual void Use() { }
}
