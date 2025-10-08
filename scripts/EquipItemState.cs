using Godot;

[GlobalClass]
public partial class EquipItemState : State
{
  [Export] public EquipItem Item { get; private set; }

  public override void Enter()
  {
    base.Enter();
    Item.Visible = true;
  }

  public override void Exit()
  {
    base.Exit();
    Item.Visible = false;
  }
}
