using Godot;
using Godot.Collections;

[GlobalClass]
public partial class ParallelState : State
{
  public Array<State> ChildStates { get; private set; } = new Array<State>();

  public override void Init()
  {
    var children = GetChildren();
    foreach (var child in children)
    {
      if (child is State state)
      {
        state.StateExit += Exit;
        ChildStates.Add(state);
      }
    }
  }

  public override void Enter()
  {
    base.Enter();
    foreach (var State in ChildStates)
      State.Enter();
  }

  public override void Exit()
  {
    base.Exit();
    foreach (var State in ChildStates)
      State.Exit();
  }

  public override void Process(double delta)
  {
    base.Process(delta);
    foreach (var State in ChildStates)
      State.Process(delta);
  }

  public override void PhysicsProcess(double delta)
  {
    base.PhysicsProcess(delta);
    foreach (var State in ChildStates)
      State.PhysicsProcess(delta);
  }

  public override void Input(InputEvent @event)
  {
    base.Input(@event);
    foreach (var State in ChildStates)
      State.Input(@event);
  }

  public override void UnhandledInput(InputEvent @event)
  {
    base.UnhandledInput(@event);
    foreach (var State in ChildStates)
      State.UnhandledInput(@event);
  }

  public override void UnhandledKeyInput(InputEvent @event)
  {
    base.UnhandledKeyInput(@event);
    foreach (var State in ChildStates)
      State.UnhandledKeyInput(@event);
  }

}
