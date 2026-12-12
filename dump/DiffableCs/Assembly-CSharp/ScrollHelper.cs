//Type is in global namespace

public class ScrollHelper : MonoBehaviour
{
	internal enum 丐万丅下世下世东丅 : int
	{
		min = 0,
		center = 1,
		max = 2,
	}

	private static float 且业与与与丄与一上; //Field offset: 0x0
	private Vector3 丅丑丞丁丅与丌万丏; //Field offset: 0x20
	public UIScrollView scroll; //Field offset: 0x30
	public float ScrollSpeed; //Field offset: 0x38
	[CompilerGenerated]
	private Action 丘丕丄丐万丂下下上; //Field offset: 0x40

	public event Action 丘丕丄丐万丂下下上
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public bool 丕丅丝东丈且丟丄东
	{
		 get { } //Length: 132
	}

	private static ScrollHelper() { }

	public ScrollHelper() { }

	[CompilerGenerated]
	public void add_OnPosition(Action 丞丟丙丅下万丒丙七) { }

	public bool get_IsScrolling() { }

	private void LateUpdate() { }

	private void OnApplicationPause(bool 丐丂上丁丂万且且不) { }

	private void OnDisable() { }

	[CompilerGenerated]
	public void remove_OnPosition(Action 丞丟丙丅下万丒丙七) { }

	public void ScrollToObject(Transform 丏丆丌下三东与丈东, 丐万丅下世下世东丅 丝下丈丕与丁丕丈丌 = 1, float 万丏丐丒七丁丙丈丕 = 0) { }

	public void ScrollToObjectImmediately(Transform 丏丆丌下三东与丈东, 丐万丅下世下世东丅 丝下丈丕与丁丕丈丌 = 1, float 万丏丐丒七丁丙丈丕 = 0) { }

	private void 丛业一且丟专丈丗丂() { }

	private Vector3 丞专丅上且丛下万丈(Transform 与丌丑丗丑丕且七丂, 丐万丅下世下世东丅 丝下丈丕与丁丕丈丌 = 1, float 万丏丐丒七丁丙丈丕 = 0) { }

}
