//Type is in global namespace

public abstract class TransportEngineBase : PGBehaviour
{
	public bool extrapolationSync; //Field offset: 0x50
	public float TouchDeadZone; //Field offset: 0x54
	public float TouchLerpV; //Field offset: 0x58
	public float TouchLerpH; //Field offset: 0x5C
	protected int 丘丆丏丞丅东丗丅丞; //Field offset: 0x60
	protected float 丒不丈丒与丄七一且; //Field offset: 0x64
	protected PhotonView 丅丄丑东丏丝丛业丘; //Field offset: 0x68

	internal override float 丈丆丌东丏丁丙丛丈
	{
		internal get { } //Length: 243
	}

	internal abstract float 丑丂万丆丁丛丑丅丘
	{
		internal get { } //Length: 0
	}

	protected TransportEngineBase() { }

	protected override void Awake() { }

	internal abstract float 下与七丄丈七下丄丅() { }

	internal override float 丐七与丞三七不丒世() { }

}
