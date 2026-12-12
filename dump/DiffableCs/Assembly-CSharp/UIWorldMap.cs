//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/World Map")]
[ExecuteInEditMode]
public class UIWorldMap : UIWorldMapBase
{
	private static UIWorldMap 丕丘丅且丙一万丞东; //Field offset: 0x0
	public GameObject marker; //Field offset: 0x350
	public List<UISprite> worldmapSprites; //Field offset: 0x358
	private GameObject 丗下丘丘七世万世下; //Field offset: 0x360
	private UISlider 丌丗丏丗专丑丛丈东; //Field offset: 0x368
	protected int 丑世丘丑下丆丂丛丝; //Field offset: 0x370
	private NJGMapItem 丗丟丒与丐专丟业业; //Field offset: 0x378

	public static UIWorldMap 上业三三专丝世业世
	{
		 get { } //Length: 391
	}

	public UIWorldMap() { }

	public static UIWorldMap get_instance() { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 万丙且丕丑丛丕下下) { }

	public void OnClick() { }

	public void OnDoubleClick() { }

	public void OnHoverOut() { }

	public void OnHoverOver() { }

	public void OnPress(bool 七丄丗专丄三三丐丈) { }

	protected virtual void Update() { }

	private void 一丑丈专丟丆丒丗丝() { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

}
