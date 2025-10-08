using Godot;

public abstract partial class State : Node
{
  [Signal] public delegate void StateEnterEventHandler();
  [Signal] public delegate void StateExitEventHandler();

  [Signal] public delegate void StateProcessEventHandler(double delta);
  [Signal] public delegate void StatePhysicsProcessEventHandler(double delta);
  [Signal] public delegate void StateInputEventHandler(InputEvent @event);
  [Signal] public delegate void StateUnhandledInputEventHandler(InputEvent @event);
  [Signal] public delegate void StateUnhandledKeyInputEventHandler(InputEvent @event);

  public bool IsRoot { get; private set; } = false;

  public override void _Ready()
  {
    IsRoot = GetParentOrNull<State>() == null;
    Init();
  }

  public override void _Process(double delta)
  {
    if (IsRoot) Process(delta);
  }

  public override void _PhysicsProcess(double delta)
  {
    if (IsRoot) PhysicsProcess(delta);
  }

  public override void _Input(InputEvent @event)
  {
    if (IsRoot) Input(@event);
  }

  public override void _UnhandledInput(InputEvent @event)
  {
    if (IsRoot) UnhandledInput(@event);
  }

  public override void _UnhandledKeyInput(InputEvent @event)
  {
    if (IsRoot) UnhandledKeyInput(@event);
  }

  public virtual void Init() { }

  public virtual void Enter()
  {
    EmitSignal(SignalName.StateEnter);
  }

  public virtual void Exit()
  {
    EmitSignal(SignalName.StateExit);
  }

  public virtual void Process(double delta)
  {
    EmitSignal(SignalName.StateProcess, delta);
  }

  public virtual void PhysicsProcess(double delta)
  {
    EmitSignal(SignalName.StatePhysicsProcess, delta);
  }

  public virtual void Input(InputEvent @event)
  {
    EmitSignal(SignalName.StateInput, @event);
  }

  public virtual void UnhandledInput(InputEvent @event)
  {
    EmitSignal(SignalName.StateUnhandledInput, @event);
  }

  public virtual void UnhandledKeyInput(InputEvent @event)
  {
    EmitSignal(SignalName.StateUnhandledKeyInput, @event);
  }
}
