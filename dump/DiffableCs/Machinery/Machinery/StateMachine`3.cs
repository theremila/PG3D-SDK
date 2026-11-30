namespace Machinery;

[Nullable(0)]
[NullableContext(1)]
public sealed class StateMachine
{
	private readonly TContext _context; //Field offset: 0x0
	private TState _currentState; //Field offset: 0x0
	private int _lock; //Field offset: 0x0

	public TContext Context
	{
		 get { } //Length: 5
	}

	public TState CurrentState
	{
		 get { } //Length: 5
	}

	public StateMachine`3(TContext context, TState initialState) { }

	public TContext get_Context() { }

	public TState get_CurrentState() { }

	private void ProcessEventUnchecked(TEvent ev) { }

	public bool TryProcessEvent(TEvent ev) { }

}
