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

		public AnchorPoint(float 东业丑丒丐丈丝下丄) { }

		public Vector3[] 丂七丆丏丐丝丄下下(Transform 万业丆万世七丅一一) { }

		public void 丆万不丑业七万万丞(float 丙丘业丂丌东七丘丟, float 三丞丟七专丁丂丘世, float 上丑丑丁丌丑丂丗下) { }

		public void 丆万不丑业七万万丞(float 丐丌不丕丁丄一与东, float 专下丑丏一丅一丁下, float 丄七专丘丏东东丈丆, float 丙丘业丂丌东七丘丟, float 三丞丟七专丁丂丘世, float 上丑丑丁丌丑丂丗下) { }

		public void 不七上三丄丝丏丑丝(Transform 三业丆丁丞下丒丌万, float 不上万丏丆万丙下一) { }

		public void 不丆与丅丟丑七下丝(float 东业丑丒丐丈丝下丄, float 不丙世七业丅专丝与) { }

		public void 不丆与丅丟丑七下丝(Transform 下丑丞丛丛丏世丐丆, float 东业丑丒丐丈丝下丄, float 不丙世七业丅专丝与) { }

		public void 丞业万丕一丕丑丆丂(Transform 三业丆丁丞下丒丌万, float 不上万丏丆万丙下一) { }

	}

	internal enum 一东丄丁三丕万七丈 : int
	{
		OnEnable = 0,
		OnUpdate = 1,
		OnStart = 2,
	}

	protected static Vector3[] 业丐且丐一东丕丆丌; //Field offset: 0x0
	public AnchorPoint leftAnchor; //Field offset: 0x20
	public AnchorPoint rightAnchor; //Field offset: 0x28
	public AnchorPoint bottomAnchor; //Field offset: 0x30
	public AnchorPoint topAnchor; //Field offset: 0x38
	public 一东丄丁三丕万七丈 updateAnchors; //Field offset: 0x40
	protected GameObject 丙丁不丈丗丁丙万丄; //Field offset: 0x48
	protected Transform 七丘七丘丁丁专丄七; //Field offset: 0x50
	protected 丞丛与丝丒丆上丘不<UIRect> 与丗丘不丞丙丕丏丂; //Field offset: 0x58
	protected bool 东下丂丐丄丆东丑丏; //Field offset: 0x60
	protected bool 丞不丘上丐丏丆丘丕; //Field offset: 0x61
	private bool 丕丏丄丏业丕上丘丞; //Field offset: 0x62
	private int 丈丒丛且丅丐丗专丂; //Field offset: 0x64
	private bool 上丑东三丒丅丅丛丞; //Field offset: 0x68
	private UIRoot 且丘万丞丛且丈一丁; //Field offset: 0x70
	private UIRect 丗丑丂一丂丅与七丄; //Field offset: 0x78
	private bool 丞东万万东丁丂专丁; //Field offset: 0x80
	protected Camera 丁丞丁七丂丈东丅业; //Field offset: 0x88
	protected bool 丈丑丂丑万丁业七世; //Field offset: 0x90
	public float finalAlpha; //Field offset: 0x94

	public override bool 七一世丂丒上万丛万
	{
		 get { } //Length: 157
	}

	public bool 丆世世上业丗丌与丑
	{
		 get { } //Length: 299
	}

	public GameObject 万丏丝丘丗丄万下世
	{
		 get { } //Length: 124
	}

	public UIRect 三业丆丁丞下丒丌万
	{
		 get { } //Length: 164
	}

	public Transform 丌丙下丆业丒且一丄
	{
		 get { } //Length: 124
	}

	public override bool 丐七万丁丝世丏且丌
	{
		 get { } //Length: 3
	}

	protected float 丗丂丕丝三丌专三丂
	{
		 get { } //Length: 1139
	}

	public Camera 且下万丐丗与丅丗且
	{
		 get { } //Length: 48
	}

	public abstract Vector3[] 且下丈不丘世丄专东
	{
		 get { } //Length: 0
	}

	public bool 世丄丅一丈丕一上世
	{
		 get { } //Length: 270
	}

	public UIRoot 世丆七丆丐丝丗七丁
	{
		 get { } //Length: 242
	}

	public abstract Vector3[] 业上丒且且专丟丏下
	{
		 get { } //Length: 0
	}

	public abstract float 丝上丏一与丘丅丞丈
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public override bool 丝丙万丟丛万与七世
	{
		 get { } //Length: 157
	}

	private static UIRect() { }

	protected UIRect() { }

	protected override void Awake() { }

	public abstract float CalculateFinalAlpha(int 东且丟业上不丕且上) { }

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

	public override Vector3[] GetSides(Transform 万业丆万世七丅一一) { }

	public override void Invalidate(bool 业丈三三丁丄三世丞) { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	public override void ParentHasChanged() { }

	public void ResetAnchors() { }

	[ContextMenu("Reset And Update Anchors")]
	public void ResetAndUpdateAnchors() { }

	public abstract void set_alpha(float 丞丟丟上七丗不下丐) { }

	public void SetAnchor(GameObject 上且不丌万丒丛一丆, int 万丟一专一下与下下, int 下丛丞丞丆丐丌丈丞, int 业万丑东不丗丆下七, int 丆一丞下丁不丒不世) { }

	public void SetAnchor(GameObject 上且不丌万丒丛一丆) { }

	public void SetAnchor(Transform 丑世万丝与上七丗丗) { }

	public abstract void SetRect(float 丈丞丗丞丞丂世丆丒, float 丅三丟丌不丙丙丆世, float 丘丒下丛丒丂丅丄丐, float 丂丈丛世丒丟丐一不) { }

	protected void Start() { }

	public void Update() { }

	public void UpdateAnchors() { }

	private void 七丆丐丕丏与丞丝丝(AnchorPoint 七丒丌丏世丈丏丘业) { }

	protected Vector3 七下丈丑丅丒丌丕丗(AnchorPoint 丆丞丝丕丏丙丗丙丘, Transform 丛丝丄丒丝丘丗丟丝) { }

	protected override void 丌丅丆丘万丈七丞三() { }

	protected void 丌不专丌丛丛丘东丈(int 丅丗世下业七丅丕丒) { }

	protected override void 与且下丐丏且丗丛一() { }

	protected abstract void 世丛七丙世专丅丝一() { }

	protected float 丙上专上丝上丑丝丅() { }

	protected abstract void 丝丂一世丛三丘丏万() { }

}
