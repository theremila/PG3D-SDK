//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Minimap")]
[ExecuteInEditMode]
public class UIMiniMap : UIMiniMapBase
{
	private static UIMiniMap 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	public static Action<Vector3> onMapDoubleClick; //Field offset: 0x8
	public UIWidget miniMapWidget; //Field offset: 0x408
	private UIPanel 且丆丗一丒丒七丗业; //Field offset: 0x410
	protected int 且丅丌丈丂丄丙且丂; //Field offset: 0x418
	private Vector3 丈与丟丆丒丐专丆专; //Field offset: 0x41C

	private UIPanel 一万丛东业丘丙丟丕
	{
		private get { } //Length: 153
	}

	public static UIMiniMap 下万丝丛业丁一丕丁
	{
		 get { } //Length: 391
	}

	public UIMiniMap() { }

	protected virtual void Awake() { }

	public static UIMiniMap get_instance() { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 世丅丐丆丘业丂丒丂) { }

	public void OnDoubleClick() { }

	protected virtual void OnEnable() { }

	public void OnHoverOut() { }

	public void OnHoverOver() { }

	protected virtual void Start() { }

	public virtual void UpdateAlignment() { }

	private UIPanel 上下下丟与丙丅丕专() { }

	protected virtual UIMapArrow 且丑丏世丝东丑下与(object 丌东丐丄丄世下世万) { }

}
