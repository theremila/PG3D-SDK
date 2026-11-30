namespace PuppeteerSharp;

internal interface ITarget
{

	public IBrowser Browser
	{
		 get { } //Length: 0
	}

	public string TargetId
	{
		 get { } //Length: 0
	}

	public TargetType Type
	{
		 get { } //Length: 0
	}

	public IBrowser get_Browser() { }

	public string get_TargetId() { }

	public TargetType get_Type() { }

}
