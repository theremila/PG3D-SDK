//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/World Map")]
[ExecuteInEditMode]
public class UIWorldMap : UIWorldMapBase
{
	private static UIWorldMap 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	public GameObject marker; //Field offset: 0x350
	public List<UISprite> worldmapSprites; //Field offset: 0x358
	private GameObject 业丛丂丙万上丘丂丕; //Field offset: 0x360
	private UISlider 一专丛三专不丄丞丗; //Field offset: 0x368
	protected int 且丅丌丈丂丄丙且丂; //Field offset: 0x370
	private NJGMapItem 丆东丐丐一丆丑与一; //Field offset: 0x378

	public static UIWorldMap 下万丝丛业丁一丕丁
	{
		 get { } //Length: 391
	}

	public UIWorldMap() { }

	public static UIWorldMap get_instance() { }

	public virtual UIMapIconBase GetEntry(NJGMapItem 世丅丐丆丘业丂丒丂) { }

	public void OnClick() { }

	public void OnDoubleClick() { }

	public void OnHoverOut() { }

	public void OnHoverOver() { }

	public void OnPress(bool 专丄丟丂丂丐丟七丞) { }

	protected virtual void Update() { }

	private void 七丕丟三丑丌丝一丐() { }

	protected virtual void 丝丂一世丛三丘丏万() { }

}
