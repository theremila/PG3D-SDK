//Type is in global namespace

internal class TriggerObject : MonoBehaviour, 丌三业丗丞与丕下丅
{
	internal PhotonView 丕丐丒业下丏丗丌且; //Field offset: 0x20
	[CompilerGenerated]
	private Action<Int32> 上丐丌东丑不丝不万; //Field offset: 0x28
	private bool 丕丌丞丐丘丞丒上丝; //Field offset: 0x30
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x38
	public float indicationOffset; //Field offset: 0x40

	internal event Action<Int32> 上丐丌东丑不丝不万
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	public TriggerObject() { }

	public void ActivateTrigger(bool 丄三与丕丄且丑丐专) { }

	private void Awake() { }

	public override bool OnEventFired(byte 东三丑丗丟丟丑丘与, Object[] 丐丂丑丁且上一三丟) { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	[CompilerGenerated]
	internal void 一丙丗丗丟丂丅世一(Action<Int32> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal void 丌且万丝东丂丈丘丝(Action<Int32> 丞丟丙丅下万丒丙七) { }

	private void 不丛丅丈不专丌一丏(int 丂丌万丞下一且丁丁) { }

}
