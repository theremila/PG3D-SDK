namespace Machinery;

[NullableContext(1)]
public interface IState
{

	public void OnEntered(TContext context, TEvent ev, TState oldState) { }

	public void OnEntering(TContext context, TEvent ev, TState oldState) { }

	public void OnExited(TContext context, TEvent ev, TState newState) { }

	public void OnExiting(TContext context, TEvent ev, TState newState) { }

	public void OnRemain(TContext context, TEvent ev) { }

	public bool TryCreateNewState(TContext context, TEvent ev, out TState newState) { }

}
