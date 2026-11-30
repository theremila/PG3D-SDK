namespace BestHTTP;

internal sealed class FileConnection : ConnectionBase
{

	public FileConnection(string serverAddress) { }

	internal virtual void Abort(HTTPConnectionStates newState) { }

	protected virtual void ThreadFunc(object param) { }

}
