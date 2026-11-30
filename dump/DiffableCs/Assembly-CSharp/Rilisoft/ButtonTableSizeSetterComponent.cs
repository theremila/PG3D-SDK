namespace Rilisoft;

[ExecuteInEditMode]
[RequireComponent(typeof(UIWidget))]
public class ButtonTableSizeSetterComponent : MonoBehaviour
{
	[SerializeField]
	private int _padding; //Field offset: 0x20
	[SerializeField]
	private UITable _table; //Field offset: 0x28
	[SerializeField]
	private List<UIWidget> _tableWidgets; //Field offset: 0x30

	public ButtonTableSizeSetterComponent() { }

	private void Awake() { }

	[ContextMenu("Execute")]
	public void Execute() { }

	private void OnDestroy() { }

}
