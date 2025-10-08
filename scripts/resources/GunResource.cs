using Godot;


[GlobalClass]
public partial class GunResource : WeaponResource
{
  [Export] public PackedScene BulletScene { get; private set; }
  [Export] public int AmmoCapacity = 2;
  [Export] public int AmmoReserveCapacity = 4;
  [Export] public float ReloadTime = 2.0f;
  [Export] public int ShotPelletCount { get; private set; } = 5;
  [Export(PropertyHint.Range, "0,180,degrees")]
  public float ShotSpread { get; private set; } = 15.0f;
}
