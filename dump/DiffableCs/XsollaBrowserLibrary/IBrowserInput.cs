//Type is in global namespace

internal interface IBrowserInput
{

	public IBrowserKeyboardInput Keyboard
	{
		 get { } //Length: 0
	}

	public IBrowserMouseInput Mouse
	{
		 get { } //Length: 0
	}

	public IBrowserKeyboardInput get_Keyboard() { }

	public IBrowserMouseInput get_Mouse() { }

}
