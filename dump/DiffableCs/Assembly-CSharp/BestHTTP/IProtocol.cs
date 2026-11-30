namespace BestHTTP;

public interface IProtocol
{

	public bool IsClosed
	{
		 get { } //Length: 0
	}

	public bool get_IsClosed() { }

	public void HandleEvents() { }

}
