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
	private LineRenderer 丆丘世丄丘一丆丝七; //Field offset: 0x60

	public Rope() { }

	public void AutoSetupPoints() { }

	private void Awake() { }

	public void CollectImmediateChildren() { }

	public void Init(List<Transform> 丝东三万丂丅丒丞丙, Material 丞上丒丏丆上丟丂丟) { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private void 万丝丁万上丝丗丟东(bool 七且业上不七一丆丕) { }

	private void 三上丝丈丝丝万丌丗(ConfigurableJoint 丕下丂不丑丘丏丈万, Rigidbody 丕丒丞业丒丄丛丐丑) { }

	private ConfigurableJoint 与丝万丏上三丄丑且(Transform 上丅丟丂丌东丛下丝, Rigidbody 丕丒丞业丒丄丛丐丑) { }

	private void 且丝丌丁丗丘专世丘() { }

}
