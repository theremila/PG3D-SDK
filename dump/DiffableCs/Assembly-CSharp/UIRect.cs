//Type is in global namespace

public abstract class UIRect : MonoBehaviour
{
	internal class AnchorPoint
	{
		public Transform target; //Field offset: 0x10
		public float relative; //Field offset: 0x18
		public int absolute; //Field offset: 0x1C
		public UIRect rect; //Field offset: 0x20
		public Camera targetCam; //Field offset: 0x28

		public AnchorPoint() { }

		public AnchorPoint(float 专万丌丐世丒丞一专) { }

		public void 丈不万丟东专丟业丒(float 专万丌丐世丒丞一专, float 丂丈万丕专丘三丌专) { }

		public void 丈不万丟东专丟业丒(Transform 上世业且丁丝且丆丘, float 专万丌丐世丒丞一专, float 丂丈万丕专丘三丌专) { }

		public void 上丏丏世东专丕不与(Transform 不丘丗世丛丗丈不丏, float 丑丏东丏丐丂与丁丆) { }

		public void 与且东下上丑丂丞丂(float 丏丂丞与东万丕且丐, float 七丂上与三丌丅业丙, float 丛丘丒丐不丛丅丏东) { }

		public void 与且东下上丑丂丞丂(float 三丝丙丟且与世丘专, float 丂万且下下丛丛丁下, float 丄专丗丛业丘上丗万, float 丏丂丞与东万丕且丐, float 七丂上与三丌丅业丙, float 丛丘丒丐不丛丅丏东) { }

		public Vector3[] 丙不丐丛丝丒三丈丑(Transform 下丕丙专丕丅且丅丝) { }

		public void 东丘丐下丈上一上丅(Transform 不丘丗世丛丗丈不丏, float 丑丏东丏丐丂与丁丆) { }

	}

	internal enum 丌不丁丘且丅丕丁且 : int
	{
		OnEnable = 0,
		OnUpdate = 1,
		OnStart = 2,
	}

	protected static Vector3[] 丂上丑丑丒丘七三丝; //Field offset: 0x0
	public AnchorPoint leftAnchor; //Field offset: 0x20
	public AnchorPoint rightAnchor; //Field offset: 0x28
	public AnchorPoint bottomAnchor; //Field offset: 0x30
	public AnchorPoint topAnchor; //Field offset: 0x38
	public 丌不丁丘且丅丕丁且 updateAnchors; //Field offset: 0x40
	protected GameObject 丌丆丂丑丟丟丙一与; //Field offset: 0x48
	protected Transform 七三业专丙丄丝上丈; //Field offset: 0x50
	protected 专丒三丂丘丞三三丂<UIRect> 上一东丌丛丝三丆丁; //Field offset: 0x58
	protected bool 一且上丂且与丆上丂; //Field offset: 0x60
	protected bool 丈丛丒丈与丆丕三丗; //Field offset: 0x61
	private bool 丂丆丗业丗丕丏专丅; //Field offset: 0x62
	private int 丘七一与丒丑上一专; //Field offset: 0x64
	private bool 业丝不丗万东丏七世; //Field offset: 0x68
	private UIRoot 七丁丗与丟丁丄三三; //Field offset: 0x70
	private UIRect 一丌丁丟丕与丆丛万; //Field offset: 0x78
	private bool 万三丄丁丈丙丂三万; //Field offset: 0x80
	protected Camera 丄丄丌东丝丏丙丄丛; //Field offset: 0x88
	protected bool 丈丅丑万世丘丏与丁; //Field offset: 0x90
	public float finalAlpha; //Field offset: 0x94

	public abstract Vector3[] 丁丗一丗业丅且专丟
	{
		 get { } //Length: 0
	}

	public override bool 丂丌丂专东专业丞丝
	{
		 get { } //Length: 157
	}

	public bool 七万业东专丆三万上
	{
		 get { } //Length: 270
	}

	public Transform 上专七万丂丅丑七丙
	{
		 get { } //Length: 124
	}

	public UIRoot 下丑丆丘专丙丌与丆
	{
		 get { } //Length: 242
	}

	public UIRect 不丘丗世丛丗丈不丏
	{
		 get { } //Length: 164
	}

	public abstract float 丗丑丝丛不丄业丁万
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public override bool 丕丆且万丟丕东丆丅
	{
		 get { } //Length: 3
	}

	protected float 业丁丑丂丒丟业丄丐
	{
		 get { } //Length: 1139
	}

	public override bool 业丏不丕与丐丛丈丄
	{
		 get { } //Length: 157
	}

	public GameObject 东丝丂丝丕丟上丗丞
	{
		 get { } //Length: 124
	}

	public abstract Vector3[] 丞丏丐丘不丁丌丏丘
	{
		 get { } //Length: 0
	}

	public bool 丞丛丘丕丆七丑丅丑
	{
		 get { } //Length: 299
	}

	public Camera 丞丝丙丕上丕丒丞丒
	{
		 get { } //Length: 48
	}

	private static UIRect() { }

	protected UIRect() { }

	protected override void Awake() { }

	public abstract float CalculateFinalAlpha(int 丞丟丌三上三一丏且) { }

	public abstract float get_alpha() { }

	public Camera get_anchorCamera() { }

	public GameObject get_cachedGameObject() { }

	public Transform get_cachedTransform() { }

	public override bool get_canBeAnchored() { }

	public bool get_isAnchored() { }

	public override bool get_isAnchoredHorizontally() { }

	public override bool get_isAnchoredVertically() { }

	public bool get_isFullyAnchored() { }

	public abstract Vector3[] get_localCorners() { }

	public UIRect get_parent() { }

	public UIRoot get_root() { }

	public abstract Vector3[] get_worldCorners() { }

	public override Vector3[] GetSides(Transform 下丕丙专丕丅且丅丝) { }

	public override void Invalidate(bool 丝与且万东丄丛丗专) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void ParentHasChanged() { }

	public void ResetAnchors() { }

	[ContextMenu("Reset And Update Anchors")]
	public void ResetAndUpdateAnchors() { }

	public abstract void set_alpha(float 丞丟丙丅下万丒丙七) { }

	public void SetAnchor(GameObject 丂丄丝丂业一丝丆丟, int 丅丄丆且丑丕七丂丞, int 丂丒不下丂丞丗丂一, int 七丅与东与丌与丌丒, int 丘丈专东丕世三丛丅) { }

	public void SetAnchor(GameObject 丂丄丝丂业一丝丆丟) { }

	public void SetAnchor(Transform 丝丟丟下七丟三且丞) { }

	public abstract void SetRect(float 丛丟丆丅丆丞丟丗丁, float 世下业丈东丟万丝丂, float 丗丅不丝万丝丂丁上, float 丟且丗与丙丛七丗万) { }

	protected void Start() { }

	public void Update() { }

	public void UpdateAnchors() { }

	protected float 一丆三丒丝东丒下业() { }

	protected void 丁丏丐下丒业且业万(int 丐上与七不丑且下上) { }

	protected override void 丅丞丒万丛业丟专专() { }

	protected Vector3 上丅与丄万丑丅一丒(AnchorPoint 世丒世业丂三丑丑丕, Transform 丝丏丗丛专不丅丗丘) { }

	protected abstract void 下东三丏与专万且丟() { }

	protected abstract void 丌丑丒丑丗丗万丘丏() { }

	private void 丑丌丁且丅万丞东丅(AnchorPoint 丄丕丙一丌万且世丞) { }

	protected override void 世丆丑丛丗丒丅丁三() { }

}
