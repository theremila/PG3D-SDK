namespace BestHTTP.Futures;

public enum FutureState : int
{
	Pending = 0,
	Processing = 1,
	Success = 2,
	Error = 3,
}
