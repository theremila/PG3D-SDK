//Type is in global namespace

[AddComponentMenu("NGUI/Interaction/Button Message (Legacy)")]
public class UIButtonMessage : MonoBehaviour
{
	internal enum 丒七丕丛不丄三下丌 : int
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
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x30
	public bool includeChildren; //Field offset: 0x34
	private bool 丈丅丑万世丘丏与丁; //Field offset: 0x35

	public UIButtonMessage() { }

	private void OnClick() { }

	private void OnDoubleClick() { }

	private void OnEnable() { }

	private void OnHover(bool 业世丐东丐丗丞万丌) { }

	private void OnPress(bool 丁丟丗丏丑丙七丑不) { }

	private void OnSelect(bool 丅丌丌丈万业丆且七) { }

	private void Start() { }

	private void 丟上丘与七丟丂业丁() { }

}
