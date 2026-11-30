namespace NJG;

public abstract class UIMiniMapBase : UIMapBase
{
	internal enum 丝上世丄丆丕丗下丒 : int
	{
		ZoomIn = 0,
		ZoomOut = 1,
	}

	private static UIMiniMapBase 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	public static UIMiniMapBase inst; //Field offset: 0x8
	public static Action<Vector3> onMapClick; //Field offset: 0x10
	public Vector3 targetAngle; //Field offset: 0x338
	public KeyCode lockKey; //Field offset: 0x344
	public GameObject northIcon; //Field offset: 0x348
	public KeyCode mapKey; //Field offset: 0x350
	public int overlayBorderOffset; //Field offset: 0x354
	private bool 业丌丝万业一下一丌; //Field offset: 0x358
	private GameObject 丑丑且七丄下丘与世; //Field offset: 0x360
	protected Vector2 万丂丗丌丘丙东丏上; //Field offset: 0x368
	protected Transform 丁业不丝丄世七不丗; //Field offset: 0x370
	protected List<NJGMapItem> 丛丂专世且上丕丁丗; //Field offset: 0x378
	protected List<NJGMapItem> 丟七丄不下丁丗专丑; //Field offset: 0x380
	protected List<UIMapArrow> 丝丞丌下七丏上丏丗; //Field offset: 0x388
	protected List<UIMapArrow> 丗丙且丁上丒世丛丌; //Field offset: 0x390
	private NJGMapItem 丒丛丝万世东三丏丈; //Field offset: 0x398
	protected int 丛世丘丞业丄丐丟丂; //Field offset: 0x3A0
	private 与与丗丟下丌丟丙丛 丕三丄丏丘与与丆丛; //Field offset: 0x3A4
	private Vector2 丘丑与丞世东丏丏专; //Field offset: 0x3A8
	protected Vector3 丒丙业丐丘不三东七; //Field offset: 0x3B0
	protected Vector3 不丐丘专专丂丒与东; //Field offset: 0x3BC
	protected Vector3 丗专丑丗丏一丏丄丌; //Field offset: 0x3C8
	protected Vector3 丌丞丐丏丕丄且丄丈; //Field offset: 0x3D4
	private float 丒丅丘丟业丈丐丐丐; //Field offset: 0x3E0
	private Vector3 三下丒与三丛丂三丏; //Field offset: 0x3E4
	private float 丏丅专丘丒且丟丕丆; //Field offset: 0x3F0
	private Vector2 丘上丌万三丛丛一且; //Field offset: 0x3F4
	private float 丟不丏七丑业业世与; //Field offset: 0x3FC
	private float 丟丝丕丘丛丁丝业丝; //Field offset: 0x400
	private float 一上专丘丞丒丄三三; //Field offset: 0x404

	public static bool 七丕丗丏万丅丛丗丁
	{
		 get { } //Length: 102
	}

	protected virtual Vector3 业丄丌下丅东丈世东
	{
		 get { } //Length: 75
	}

	public Transform 丞世丙丏丕丒一丅万
	{
		 get { } //Length: 563
	}

	protected UIMiniMapBase() { }

	protected virtual void Awake() { }

	public override void DeleteArrow(UIMapArrow 丈不世上世丑丏丕丌) { }

	public Transform get_arrowRoot() { }

	public static bool get_initialized() { }

	public bool IsExactVisible(Vector3 三三丟丝丕丝上丕专) { }

	protected virtual void OnDestroy() { }

	public void ToggleWorldMap() { }

	protected virtual void Update() { }

	public override void UpdateAlignment() { }

	protected virtual void 丂丄丛丘丒丅丏丄丙(UIMapIconBase 与丟与且业业业丕东) { }

	private bool 丈丝专丒万丐丗丌丈(Vector3 三三丟丝丕丝上丕专, Vector3 丛一丑三一下丌世与, Vector3 丆丅专一丑世丕丞丟, Vector3 且丗丌东丕东丏三丙) { }

	protected virtual void 与丙下丛丄丏丝丆三(NJGMapItem 世丅丐丆丘业丂丒丂) { }

	protected void 与丝丌下丌东丒万丆() { }

	protected virtual void 丏万丝丑上丈与世丁() { }

	protected virtual void 丏专丈上丁丒业丅丄(Vector2 丈丗丘丒七丙丂丁上) { }

	protected void 丐丅万世且一丕与丁(UIMapIconBase 与丟与且业业业丕东, NJGMapItem 世丅丐丆丘业丂丒丂, Vector3 丐丝丕丈上丏三与万) { }

	protected virtual Vector3 且与丐一不丙与丕丅() { }

	protected override UIMapArrow 且丑丏世丝东丑下与(object 丌东丐丄丄世下世万) { }

	private Vector3 丛专丐丟专丏丁丑丟(float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世, float 丁丄丘三上丝丌丒丒, float 丘业专丕丄丗丑丕一) { }

	protected virtual Transform 丛东万下东丞不丘丘() { }

	protected virtual void 丝丂一世丛三丘丏万() { }

	protected bool 丟三不丂丝下丆丝丙(Vector3 三三丟丝丕丝上丕专) { }

}
