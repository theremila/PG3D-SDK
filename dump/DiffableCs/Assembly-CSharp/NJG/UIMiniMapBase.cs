namespace NJG;

public abstract class UIMiniMapBase : UIMapBase
{
	internal enum 丞丑且丞丝丘专上丞 : int
	{
		ZoomIn = 0,
		ZoomOut = 1,
	}

	private static UIMiniMapBase 丕丘丅且丙一万丞东; //Field offset: 0x0
	public static UIMiniMapBase inst; //Field offset: 0x8
	public static Action<Vector3> onMapClick; //Field offset: 0x10
	public Vector3 targetAngle; //Field offset: 0x338
	public KeyCode lockKey; //Field offset: 0x344
	public GameObject northIcon; //Field offset: 0x348
	public KeyCode mapKey; //Field offset: 0x350
	public int overlayBorderOffset; //Field offset: 0x354
	private bool 丒下三丁丟上丏丅专; //Field offset: 0x358
	private GameObject 万丘丄丛丘丅七丟丗; //Field offset: 0x360
	protected Vector2 丝丂丗丘丆丂丈丏下; //Field offset: 0x368
	protected Transform 三丐丅丈丝不丂丗七; //Field offset: 0x370
	protected List<NJGMapItem> 丙丟丆七丝三丅丂丘; //Field offset: 0x378
	protected List<NJGMapItem> 东且丅丞丙三上丈丞; //Field offset: 0x380
	protected List<UIMapArrow> 且一丒不丘七三上丄; //Field offset: 0x388
	protected List<UIMapArrow> 丅丈丄丛且与丂三丆; //Field offset: 0x390
	private NJGMapItem 万下丏丄丙一丅丂三; //Field offset: 0x398
	protected int 丟丆专丞业丗丗丙丅; //Field offset: 0x3A0
	private 丄丗丕一丘丟丌丝专 丌丐七丟三与丁丗丄; //Field offset: 0x3A4
	private Vector2 丟丘丞七丑丑丟丅丘; //Field offset: 0x3A8
	protected Vector3 丆丆丂业丛专丝且丏; //Field offset: 0x3B0
	protected Vector3 丂丟丗丄不丝万丛丝; //Field offset: 0x3BC
	protected Vector3 丁丛丁不丝万丘丙与; //Field offset: 0x3C8
	protected Vector3 万丆不三专丅丝丈丘; //Field offset: 0x3D4
	private float 世丞且丕与丝万业丞; //Field offset: 0x3E0
	private Vector3 丟丟丗不三七丗三丏; //Field offset: 0x3E4
	private float 世与丟丈下且丒与丅; //Field offset: 0x3F0
	private Vector2 丂丐丗七丗丁专丂一; //Field offset: 0x3F4
	private float 丛丅丙丛上丌丕丌丐; //Field offset: 0x3FC
	private float 丗世丌下世上丟业丝; //Field offset: 0x400
	private float 丗丂丆下专丞上丒丙; //Field offset: 0x404

	public Transform 丐三丘丙丕丑下与丞
	{
		 get { } //Length: 563
	}

	protected virtual Vector3 业丂业不万与丞三丛
	{
		 get { } //Length: 75
	}

	public static bool 丝丆下丆丑丘且下丟
	{
		 get { } //Length: 102
	}

	protected UIMiniMapBase() { }

	protected virtual void Awake() { }

	public override void DeleteArrow(UIMapArrow 丌三丅丗丄丒且丁丆) { }

	public Transform get_arrowRoot() { }

	public static bool get_initialized() { }

	public bool IsExactVisible(Vector3 上丁丄东专丅丂丏下) { }

	protected virtual void OnDestroy() { }

	public void ToggleWorldMap() { }

	protected virtual void Update() { }

	public override void UpdateAlignment() { }

	private Vector3 一一丆丄丆丞与东丒(float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂, float 不丏专丌世且丅且东, float 下丗丑丟丗丕且业万) { }

	protected virtual void 一丈丕丆丂世丛丆丌() { }

	protected virtual Vector3 丂丐丝一三丞与万东() { }

	protected virtual void 丌丌丂丁丒丛丂七丗(UIMapIconBase 且三丛丘一丄业丟丒) { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	private bool 丐专丌丑丌丌丁丐丅(Vector3 上丁丄东专丅丂丏下, Vector3 专丈且七世丐不三丕, Vector3 丂业上丁七丆丐七且, Vector3 不丆上东丆东丘丆丒) { }

	protected void 专不且下丘上专上丘() { }

	protected virtual Transform 世丗专丙丄一一丒丁() { }

	protected override UIMapArrow 丙丕丗东丏东丅万不(object 丈业丑丏丟丝丞世丕) { }

	protected virtual void 东丐且与丙丕一丝下(Vector2 丐丆丟专不专丙丙业) { }

	protected virtual void 丝且丝丟丌丄万丏丈(NJGMapItem 万丙且丕丑丛丕下下) { }

	protected void 丞丈丂上丅丄丑专丘(UIMapIconBase 且三丛丘一丄业丟丒, NJGMapItem 万丙且丕丑丛丕下下, Vector3 七丏丞世不东且丛丄) { }

	protected bool 丞丑不丂丝丟丒东七(Vector3 上丁丄东专丅丂丏下) { }

}
