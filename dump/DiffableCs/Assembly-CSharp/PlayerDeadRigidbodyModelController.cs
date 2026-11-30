//Type is in global namespace

internal class PlayerDeadRigidbodyModelController : PlayerDeadModelController
{
	[SerializeField]
	protected Rigidbody[] rigidbodiesForImpuls; //Field offset: 0x78
	[SerializeField]
	protected Rigidbody rootRigidbody; //Field offset: 0x80
	[SerializeField]
	[不丏丈丂丘丌不丒三("Generate array")]
	protected Rigidbody[] allRigidbodies; //Field offset: 0x88
	[SerializeField]
	protected Vector3[] bonePositions; //Field offset: 0x90
	[SerializeField]
	protected Quaternion[] boneRotation; //Field offset: 0x98
	[SerializeField]
	[世万业丒丝丌丑一世]
	protected Transform[] rigidbodyTransforms; //Field offset: 0xA0
	protected Transform 且丂七丕丁丅丞三丛; //Field offset: 0xA8

	public PlayerDeadRigidbodyModelController() { }

	protected override void 丑丁丏丆且丗丏不专(bool 丂东七一且丗与业丆) { }

	protected override void 世一丈丒丟丗丆丏一() { }

	protected virtual void 丙七丗丁丌七丘业丅() { }

	internal override void 丙丆与丈且丕丗专丗() { }

	protected override void 丙丒七丝三东七与丂() { }

	protected virtual void 东不丞东丂不丄不丕() { }

	protected override void 东专丑万七三与丟一(bool 丂且业世丑七丂世丁) { }

	internal virtual void 丞丝丌不专一丒专七(DeadTypeSetting 业业丏丏丙丕丟七丏, 下且丐丑丗不万丙丙 业丑丆丁七丂丙丒专) { }

}
