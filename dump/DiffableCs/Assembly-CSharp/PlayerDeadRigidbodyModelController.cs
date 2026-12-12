//Type is in global namespace

internal class PlayerDeadRigidbodyModelController : PlayerDeadModelController
{
	[SerializeField]
	protected Rigidbody[] rigidbodiesForImpuls; //Field offset: 0x78
	[SerializeField]
	protected Rigidbody rootRigidbody; //Field offset: 0x80
	[SerializeField]
	[下丞东丗一丈丏业丈("Generate array")]
	protected Rigidbody[] allRigidbodies; //Field offset: 0x88
	[SerializeField]
	protected Vector3[] bonePositions; //Field offset: 0x90
	[SerializeField]
	protected Quaternion[] boneRotation; //Field offset: 0x98
	[SerializeField]
	[且丏且丘七丟丟上七]
	protected Transform[] rigidbodyTransforms; //Field offset: 0xA0
	protected Transform 丑下丏丆丟丄不世丕; //Field offset: 0xA8

	public PlayerDeadRigidbodyModelController() { }

	internal override void 七一丒且丂丏丗业与() { }

	protected override void 上丙东丕与丞下丒丏() { }

	protected virtual void 不与下丁且与丛丗万() { }

	internal virtual void 与丅丝下丟丏一丈丄(DeadTypeSetting 丒丛丙丁丘七丞万丘, 丟丟丝丑丙丌丏丏丒 丅丁世丈丏丅丑丞丕) { }

	protected override void 丕三丟一丕专丑世东(bool 丞丂丆丌丗丟与丒丄) { }

	protected override void 世丏丒专不丟上丌七() { }

	protected virtual void 丝丞丄下丝且丞丙丒() { }

	protected override void 丞下丌丞丝丅丗与东(bool 且东丒且丌丈且丛东) { }

}
