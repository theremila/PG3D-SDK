namespace PGCompany.UI;

[RequireComponent(typeof(UIWidget))]
internal class FloatingWidget : MonoBehaviour
{
	internal enum 与丄与万丌下丞不丒 : int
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
	private 与丄与万丌下丞不丒 lerpType; //Field offset: 0x48
	[SerializeField]
	private float lerpParam; //Field offset: 0x4C

	public FloatingWidget() { }

	private void LateUpdate() { }

	private void OnEnable() { }

	internal void 丙一丈丞上万丑业丝(Transform 与世不丒业丘丝丟丒, UIPanel 丝丂丆不丁丞万一丑) { }

}
