using Godot;

[GlobalClass]
public partial class Axe : EquipItem
{
  [Export] public WeaponResource Stats;
  [Export] public HitshapeComponent HitShape;

  public override void Use()
  {
    HitShape.HealthChangeAmount = -Stats.Damage;
    AnimPlayer.Play("axe_swing");
  }
}
