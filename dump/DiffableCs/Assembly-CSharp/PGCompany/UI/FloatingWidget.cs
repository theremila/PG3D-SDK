namespace PGCompany.UI;

[RequireComponent(typeof(UIWidget))]
internal class FloatingWidget : MonoBehaviour
{
	internal enum 丂东丙东丁丐丅三万 : int
	{
		None = 0,
		Lerp = 1,
		MoveTowards = 2,
	}

	[SerializeField]
	internal UIPanel ClampPanel; //Field offset: 0x20
	[SerializeField]
	internal Transform Anchor; //Field offset: 0x28
	[SerializeField]
	internal bool ClampHorizontal; //Field offset: 0x30
	[SerializeField]
	internal bool ClampVertical; //Field offset: 0x31
	[SerializeField]
	private UIWidget _sizeWidget; //Field offset: 0x38
	[SerializeField]
	private UIWidget _body; //Field offset: 0x40
	[SerializeField]
	private 丂东丙东丁丐丅三万 lerpType; //Field offset: 0x48
	[SerializeField]
	private float lerpParam; //Field offset: 0x4C

	public FloatingWidget() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	internal void 世丅专与且万丌丗七(Transform 丈丕丌丁上上世丏万, UIPanel 七丒丄丞丟丈丙与世) { }

}
