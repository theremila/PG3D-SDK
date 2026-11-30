namespace PuppeteerSharp;

internal interface IFrame
{

	public List<IFrame> ChildFrames
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public string Url
	{
		 get { } //Length: 0
	}

	public List<IFrame> get_ChildFrames() { }

	public string get_Id() { }

	public string get_Url() { }

	public Task<IJSHandle> WaitForFunctionAsync(string script, WaitForFunctionOptions options, Object[] args) { }

}
