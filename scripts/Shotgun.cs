using Godot;

[GlobalClass]
public partial class Shotgun : EquipItem
{
  [Export] public GunResource Stats;
  [Export] public Node2D Muzzle { get; private set; }

  public int Ammo = 0, ReserveAmmo = 0;
  public bool Reloading { get; private set; } = false;

  public override void _Ready()
  {
    Ammo = Stats.AmmoCapacity;
    ReserveAmmo = Stats.AmmoReserveCapacity;
  }

  public override void Use()
  {
    if (Reloading) return;

    if (Ammo < 1)
    {
      AnimPlayer.Play("out_of_ammo");
      return;
    }

    for (int i = 0; i < Stats.ShotPelletCount; i++)
    {
      var shotDir = Vector2.FromAngle(Muzzle.GlobalRotation + Mathf.DegToRad(-Stats.ShotSpread / 2 + Stats.ShotSpread * GD.Randf()));
      var bullet = Stats.BulletScene.Instantiate<Bullet>();
      bullet.Hitbox.HealthChangeAmount = -Stats.Damage;
      bullet.Direction = shotDir;
      bullet.GlobalPosition = Muzzle.GlobalPosition;
      GetTree().Root.AddChild(bullet);
    }
    Ammo -= 1;
    AnimPlayer.Play("shoot");
  }

  public void Reload()
  {
    if (Ammo >= Stats.AmmoCapacity && ReserveAmmo < 1)
      return;

    var reloadedAmount = Mathf.Min(Stats.AmmoCapacity - Ammo, ReserveAmmo);
    Reloading = true;
    GetTree().CreateTimer(Stats.ReloadTime).Timeout += () =>
    {
      Ammo += reloadedAmount;
      ReserveAmmo -= reloadedAmount;
      Reloading = false;
    };
  }
}
