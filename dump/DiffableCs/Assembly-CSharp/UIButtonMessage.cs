//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	internal enum 业世丒丑丄丄丑丁丘 : int
	{
		OnClick = 0,
		OnMouseOver = 1,
		OnMouseOut = 2,
		OnPress = 3,
		OnRelease = 4,
		OnDoubleClick = 5,
	}

	public GameObject target; //Field offset: 0x20
	public string functionName; //Field offset: 0x28
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x30
	public bool includeChildren; //Field offset: 0x34
	private bool 丈丑丂丑万丁业七世; //Field offset: 0x35

	public UIButtonMessage() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 三丛与业业三丛丒三) { }

	private void OnPress(bool 丅丅丏丟七丐下丘丘) { }

	private void OnSelect(bool 丄且丝丘丑丏丝丈丅) { }

	private void Start() { }

	private void 与丌丙下丞丙丁一与() { }

}
