using Godot;
using Godot.Collections;

[GlobalClass]
public partial class CompoundState : State
{
  [Signal] public delegate void StateChangeEventHandler(StringName newState, StringName prevState = null);
  public Dictionary<StringName, State> ChildStates { get; private set; } = new Dictionary<StringName, State>();
  public State ActiveState { get; private set; }
  public Array<StringName> History { get; private set; } = new Array<StringName>();

  public override void Init()
  {
    var children = GetChildren();
    foreach (var child in children)
    {
      if (child is State state)
      {
        ChildStates.Add(state.Name, state);

        if (ActiveState == null)
        {
          EmitSignal(SignalName.StateChange, state.Name, ActiveState?.Name);
          ActiveState = state;
        }
        ActiveState.Enter();
      }
    }
  }

  public void ChangeState(StringName stateName)
  {
    if (!ChildStates.ContainsKey(stateName))
    {
      GD.Print(Name + " No child state found with name :" + stateName);
      return;
    }

    if (ActiveState != null)
      History.Add(ActiveState.Name);

    EmitSignal(SignalName.StateChange, stateName, ActiveState?.Name);
    ActiveState.Exit();
    ActiveState = ChildStates[stateName];
    ActiveState.Enter();
  }

  public void Back()
  {
    if (History.Count < 1)
    {
      GD.PrintErr(Name + " error! Already at first state in history");
      return;
    }

    var prevStateName = History[^1];
    History.RemoveAt(History.Count - 1);
    EmitSignal(SignalName.StateChange, prevStateName, ActiveState?.Name);
    ActiveState.Exit();
    ActiveState = ChildStates[prevStateName];
    ActiveState.Enter();
  }

  public override void Enter()
  {
    base.Enter();
    ActiveState.Enter();
  }

  public override void Exit()
  {
    base.Exit();
    ActiveState.Exit();
  }

  public override void Process(double delta)
  {
    base.Process(delta);
    ActiveState.Process(delta);
  }

  public override void PhysicsProcess(double delta)
  {
    base.PhysicsProcess(delta);
    ActiveState.PhysicsProcess(delta);
  }

  public override void Input(InputEvent @event)
  {
    base.Input(@event);
    ActiveState.Input(@event);
  }

  public override void UnhandledInput(InputEvent @event)
  {
    base.UnhandledInput(@event);
    ActiveState.UnhandledInput(@event);
  }

  public override void UnhandledKeyInput(InputEvent @event)
  {
    base.UnhandledKeyInput(@event);
    ActiveState.UnhandledKeyInput(@event);
  }

}
