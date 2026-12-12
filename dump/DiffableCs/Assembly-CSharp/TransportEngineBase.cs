//Type is in global namespace

public abstract class TransportEngineBase : PGBehaviour
{
	public bool extrapolationSync; //Field offset: 0x50
	public float TouchDeadZone; //Field offset: 0x54
	public float TouchLerpV; //Field offset: 0x58
	public float TouchLerpH; //Field offset: 0x5C
	protected int 上下不丟丕一不丏三; //Field offset: 0x60
	protected float 丒丄丒丅三丟七丅丒; //Field offset: 0x64
	protected PhotonView 丕丐丒业下丏丗丌且; //Field offset: 0x68

	internal override float 七万丕丆三丁丕世万
	{
		internal get { } //Length: 126
	}

	internal abstract float 丆丑不丝业东丈丄丏
	{
		internal get { } //Length: 0
	}

	protected TransportEngineBase() { }

	protected override void Awake() { }

	internal override float 七丒专丆与万丑丄一() { }

	internal abstract float 丏丘东不丞丙丙丅七() { }

}
