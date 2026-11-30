//Type is in global namespace

public class ScrollHelper : MonoBehaviour
{
	internal enum 一丏丒丙丞丑丝丂丏 : int
	{
		min = 0,
		center = 1,
		max = 2,
	}

	private static float 业丅丏丞丈丅丞丐世; //Field offset: 0x0
	private Vector3 丏上一且丂丄丝东丗; //Field offset: 0x20
	public UIScrollView scroll; //Field offset: 0x30
	public float ScrollSpeed; //Field offset: 0x38
	[CompilerGenerated]
	private Action 一下丑丛且丒丈东丘; //Field offset: 0x40

	public event Action 一下丑丛且丒丈东丘
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丆上丒丒不七丗丒丏
	{
		 get { } //Length: 132
	}

	private static ScrollHelper() { }

	public ScrollHelper() { }

	[CompilerGenerated]
	public void add_OnPosition(Action 丞丟丟上七丗不下丐) { }

	public bool get_IsScrolling() { }

	private void LateUpdate() { }

	private void OnApplicationPause(bool 且丞且丄丂东一且丏) { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnPosition(Action 丞丟丟上七丗不下丐) { }

	public void ScrollToObject(Transform 丁丁丛三丆丕世丏丅, 一丏丒丙丞丑丝丂丏 专丛丏丞业丅专丈丒 = 1, float 丁下三世万东业丟丏 = 0) { }

	public void ScrollToObjectImmediately(Transform 丁丁丛三丆丕世丏丅, 一丏丒丙丞丑丝丂丏 专丛丏丞业丅专丈丒 = 1, float 丁下三世万东业丟丏 = 0) { }

	private Vector3 丆丆丞丑七丞丂丐丝(Transform 丅且丗丗万且丏丕丐, 一丏丒丙丞丑丝丂丏 专丛丏丞业丅专丈丒 = 1, float 丁下三世万东业丟丏 = 0) { }

	private void 丌丞丛丑一七丝丙不() { }

}
