//Type is in global namespace

internal interface IBrowserDriver : IDisposable
{

	public IBrowserInput Input
	{
		 get { } //Length: 0
	}

	public IBrowserNavigation Navigate
	{
		 get { } //Length: 0
	}

	public IBrowserQuery Query
	{
		 get { } //Length: 0
	}

	public IBrowserRender Render
	{
		 get { } //Length: 0
	}

	public IBrowserInput get_Input() { }

	public IBrowserNavigation get_Navigate() { }

	public IBrowserQuery get_Query() { }

	public IBrowserRender get_Render() { }

}
