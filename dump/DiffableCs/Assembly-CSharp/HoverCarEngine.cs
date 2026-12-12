//Type is in global namespace

public class HoverCarEngine : TransportEngineBase
{
	[丐丂丅东东丂丂丄丆]
	public float vertical; //Field offset: 0x70
	[丐丂丅东东丂丂丄丆]
	public float horizontal; //Field offset: 0x74
	[SerializeField]
	private Transform centerOfMass; //Field offset: 0x78
	[Header("Hover")]
	[SerializeField]
	private LayerMask layersToHover; //Field offset: 0x80
	[SerializeField]
	private float hoverForce; //Field offset: 0x84
	[SerializeField]
	private float hoverHeight; //Field offset: 0x88
	[SerializeField]
	private Transform[] hoverPoints; //Field offset: 0x90
	[SerializeField]
	private Collider[] ignoreColliders; //Field offset: 0x98
	[Header("Motor")]
	[SerializeField]
	private Transform motor; //Field offset: 0xA0
	[SerializeField]
	private float steerAngleMotor; //Field offset: 0xA8
	[SerializeField]
	private float motorForce; //Field offset: 0xAC
	[SerializeField]
	private float turnForce; //Field offset: 0xB0
	[SerializeField]
	private float maxForwardSpeed; //Field offset: 0xB4
	[SerializeField]
	private float maxBackwardSpeed; //Field offset: 0xB8
	[SerializeField]
	private float maxHorizontalSpeedTime; //Field offset: 0xBC
	[SerializeField]
	private float horizontalSpeedLossTime; //Field offset: 0xC0
	private float 丟丞不丈专丞丆万七; //Field offset: 0xC4
	private float 专丕丘且丞丞业东东; //Field offset: 0xC8
	private float 不丏不上丅丘丝丆丈; //Field offset: 0xCC
	private float 丁丈且丗丈丅万且下; //Field offset: 0xD0
	private float 丈丅七丞丁上且丌且; //Field offset: 0xD4
	private float 与丂丁七世业与丐三; //Field offset: 0xD8
	private float 不世丆一丈万丒一世; //Field offset: 0xDC
	private bool 丈丛丕丂丙丐丅丞丗; //Field offset: 0xE0
	private HoverCarController 丘丘丂世丄万丛丏世; //Field offset: 0xE8
	[CompilerGenerated]
	private bool <丒且与世丄丝丕世丞>k__BackingField; //Field offset: 0xF0
	private float 专丘丟丞丅丆丆世一; //Field offset: 0xF4
	[CompilerGenerated]
	private bool <丏丁丙丈上不业丁丅>k__BackingField; //Field offset: 0xF8

	internal virtual float 丆丑不丝业东丈丄丏
	{
		internal get { } //Length: 17
	}

	internal bool 丗丐丅丁丙与丅丐丐
	{
		internal get { } //Length: 8
	}

	internal bool 世丄七丕丁丂与丟专
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	internal bool 东丙上与一世丈专丈
	{
		[CompilerGenerated]
		internal get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public HoverCarEngine() { }

	protected virtual void Awake() { }

	public void FixedUpdate() { }

	private void OnDrawGizmos() { }

	private void OnTriggerEnter(Collider 丙丁不下下丅东丄三) { }

	private void OnTriggerExit(Collider 丙丁不下下丅东丄三) { }

	private void OnTriggerStay(Collider 丙丁不下下丅东丄三) { }

	private void Update() { }

	[CompilerGenerated]
	internal bool 丁丞丒世业万丐东丘() { }

	private void 丆世丞丘丘丂丟丆丝(float 万丌丑丘丂丙丈七丛) { }

	private void 万下七与丛业丑丟丟() { }

	[CompilerGenerated]
	private void 万且丈七丕不丘丌七(bool 丞丟丙丅下万丒丙七) { }

	private void 丈丞七业一万上丕丂() { }

	[CompilerGenerated]
	internal bool 上丑丏万丅丈东丘下() { }

	private bool 下丞丑东丟丙东丟三(Collider 丌丝丅丈丛丑下丕丐) { }

	private void 丌七丗丐丑丒丘丅丏() { }

	private void 丏一不下丄丒丑下东() { }

	internal bool 丏丅丞丌丐丈专与上() { }

	[CompilerGenerated]
	private void 丏丐万丌丌丐丄东丘(bool 丞丟丙丅下万丒丙七) { }

	internal virtual float 丏丘东不丞丙丙丅七() { }

	private void 丒丁丛专丞丏专丆丆() { }

	private void 丗不一世业丄丞丆丐() { }

	internal void 丘丛丟丈不专不丌丆(七与下上丐一丄丕三 丆丁世一一三与上丄) { }

}
