//Type is in global namespace

public class StateHolder : MonoBehaviour
{
	internal class ControlGUIState
	{
		public string name; //Field offset: 0x10
		public 丕业丒丂丙一丕丘世 state; //Field offset: 0x18
		public UIBasicSprite[] sprites; //Field offset: 0x20
		public Color[] colors; //Field offset: 0x28
		public GameObject[] go; //Field offset: 0x30
		public Boolean[] active; //Field offset: 0x38
		public GameObject masked; //Field offset: 0x40
		public int maskedIdx; //Field offset: 0x48

		public ControlGUIState() { }

	}

	internal enum 丕业丒丂丙一丕丘世 : int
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
	private 丕业丒丂丙一丕丘世 丒且丏丂东丁丆丏丞; //Field offset: 0x30
	public 丕业丒丂丙一丕丘世 currentState; //Field offset: 0x34

	public 丕业丒丂丙一丕丘世 丒丕三丗七且丑丄且
	{
		 get { } //Length: 4
		 set { } //Length: 134
	}

	public StateHolder() { }

	public 丕业丒丂丙一丕丘世 get_state() { }

	public void set_state(丕业丒丂丙一丕丘世 丞丟丙丅下万丒丙七) { }

	private void 丈不万丟东专丟业丒(ControlGUIState 丒丕三丗七且丑丄且) { }

}
