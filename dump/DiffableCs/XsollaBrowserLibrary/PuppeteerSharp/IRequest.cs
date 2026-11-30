namespace PuppeteerSharp;

internal interface IRequest
{

	public IFrame Frame
	{
		 get { } //Length: 0
	}

	public bool IsNavigationRequest
	{
		 get { } //Length: 0
	}

	public IResponse Response
	{
		 get { } //Length: 0
	}

	public IFrame get_Frame() { }

	public bool get_IsNavigationRequest() { }

	public IResponse get_Response() { }

}
