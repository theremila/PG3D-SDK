namespace Rilisoft;

[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public abstract class AreaBase : MonoBehaviour
{
	internal const string 业丂丛丛丏业丑丒丙; //Field offset: 0x0
	internal const string 三丈丈丝丕丘丅世下; //Field offset: 0x0
	[SerializeField]
	private string _description; //Field offset: 0x20
	[SerializeField]
	private bool _drawGizmo; //Field offset: 0x28
	[SerializeField]
	private Color _gizmoColor; //Field offset: 0x2C
	[SerializeField]
	private Color _gizmoOutlineColor; //Field offset: 0x3C
	private Collider 三丅丞丙丒万七丏丞; //Field offset: 0x50
	[SerializeField]
	[七世与丄专丌丁七东]
	private bool _isActive; //Field offset: 0x58

	protected AreaBase() { }

	protected override void Awake() { }

	public override void CheckIn(GameObject 丄丗丈万丆丅丅丏不) { }

	public override void CheckOut(GameObject 七丆业专丒丌丌丏丄) { }

	private void Start() { }

}
