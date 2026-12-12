namespace Rilisoft;

[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public abstract class AreaBase : MonoBehaviour
{
	internal const string 专丄且丂丆丈不丐丗; //Field offset: 0x0
	internal const string 丑丘丕丂丘丘丏丟东; //Field offset: 0x0
	[SerializeField]
	private string _description; //Field offset: 0x20
	[SerializeField]
	private bool _drawGizmo; //Field offset: 0x28
	[SerializeField]
	private Color _gizmoColor; //Field offset: 0x2C
	[SerializeField]
	private Color _gizmoOutlineColor; //Field offset: 0x3C
	private Collider 丂万丙且丂丏业丙丕; //Field offset: 0x50
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private bool _isActive; //Field offset: 0x58

	protected AreaBase() { }

	protected override void Awake() { }

	public override void CheckIn(GameObject 丌丆丆丘丞丁一丘且) { }

	public override void CheckOut(GameObject 且丆丑不丄且丂东与) { }

	private void Start() { }

}
