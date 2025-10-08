using Godot;


[GlobalClass]
public partial class WeaponResource : Resource
{
  [Export] public int Damage { get; private set; } = 1;
}
