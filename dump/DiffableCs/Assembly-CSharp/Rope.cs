//Type is in global namespace

public class Rope : MonoBehaviour
{
	[Header("RigidBodies")]
	public List<Transform> points; //Field offset: 0x20
	[Header("Appearance")]
	public Material lineMaterial; //Field offset: 0x28
	public bool showLineRenderers; //Field offset: 0x30
	[Header("Physics Setup")]
	public float colliderRadius; //Field offset: 0x34
	public float rigidbodyMass; //Field offset: 0x38
	public float rigidbodyDrag; //Field offset: 0x3C
	public float rigidbodyAngularDrag; //Field offset: 0x40
	[Header("Joint - Angular")]
	public float angularStrength; //Field offset: 0x44
	public float angularDamping; //Field offset: 0x48
	public float angularMaxForce; //Field offset: 0x4C
	[Header("Joint - Projection")]
	public bool useProjection; //Field offset: 0x50
	public float projectionDistance; //Field offset: 0x54
	public float projectionAngle; //Field offset: 0x58
	private LineRenderer 一下丗丁下东与丌下; //Field offset: 0x60

	public Rope() { }

	public void AutoSetupPoints() { }

	private void Awake() { }

	public void CollectImmediateChildren() { }

	public void Init(List<Transform> 丅且与上丕丘丆三丅, Material 丛丗一丝丝丞三世上) { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private ConfigurableJoint 丅丐业丞丅丗一世万(Transform 丟不丐三且丒且丙丕, Rigidbody 世下万丌下丗世丞丝) { }

	private void 丅丘丞三丏业丁丛七(bool 万专丛丞丈丟丗上且) { }

	private void 与丑世丈丑丘丟丌丙(ConfigurableJoint 丁与丛丈丈三丟丕一, Rigidbody 世下万丌下丗世丞丝) { }

	private void 世丄业丈丆丒丆三丐() { }

}
