//Type is in global namespace

public class StateHolder : MonoBehaviour
{
	internal class ControlGUIState
	{
		public string name; //Field offset: 0x10
		public 丂七丗丑且丙三丄七 state; //Field offset: 0x18
		public UIBasicSprite[] sprites; //Field offset: 0x20
		public Color[] colors; //Field offset: 0x28
		public GameObject[] go; //Field offset: 0x30
		public Boolean[] active; //Field offset: 0x38
		public GameObject masked; //Field offset: 0x40
		public int maskedIdx; //Field offset: 0x48

		public ControlGUIState() { }

	}

	internal enum 丂七丗丑且丙三丄七 : int
	{
		active = 0,
		pressed = 1,
		blocked = 2,
		red = 3,
		green = 4,
		yellow = 5,
	}

	public ControlGUIState[] states; //Field offset: 0x20
	public Action<ControlGUIState> OnStateSet; //Field offset: 0x28
	private 丂七丗丑且丙三丄七 丐上三东丞丑丅东丑; //Field offset: 0x30
	public 丂七丗丑且丙三丄七 currentState; //Field offset: 0x34

	public 丂七丗丑且丙三丄七 丗丁丈丒丕三丗东丅
	{
		 get { } //Length: 4
		 set { } //Length: 134
	}

	public StateHolder() { }

	public 丂七丗丑且丙三丄七 get_state() { }

	public void set_state(丂七丗丑且丙三丄七 丞丟丟上七丗不下丐) { }

	private void 不丆与丅丟丑七下丝(ControlGUIState 丗丁丈丒丕三丗东丅) { }

}
