//Type is in global namespace

public interface IXsollaBrowserInput
{

	public IXsollaBrowserKeyboardInput Keyboard
	{
		 get { } //Length: 0
	}

	public IXsollaBrowserMouseInput Mouse
	{
		 get { } //Length: 0
	}

	public IXsollaBrowserKeyboardInput get_Keyboard() { }

	public IXsollaBrowserMouseInput get_Mouse() { }

}
