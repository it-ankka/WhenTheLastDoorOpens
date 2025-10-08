using Godot;

[GlobalClass]
public partial class TrailComponent : Line2D
{
  public Vector2 StartPos = Vector2.Zero;
  // Called when the node enters the scene tree for the first time.
  public override void _Ready()
  {
    ClearPoints();
    StartPos = GlobalPosition;
    AddPoint(ToLocal(StartPos));
    AddPoint(Vector2.Zero);
  }

  // Called every frame. 'delta' is the elapsed time since the previous frame.
  public override void _Process(double delta)
  {
    SetPointPosition(0, ToLocal(StartPos));
  }
}
