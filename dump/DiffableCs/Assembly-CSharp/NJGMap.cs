//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Map")]
[ExecuteInEditMode]
public class NJGMap : NJGMapBase
{
	private static NJGMap 丕丘丅且丙一万丞东; //Field offset: 0x0
	public UIAtlas atlas; //Field offset: 0x1A8
	public UISpriteData defaultSprite; //Field offset: 0x1B0
	public UICamera uiCam; //Field offset: 0x1B8

	public virtual bool 丂丙业丑且丁三丘与
	{
		 get { } //Length: 187
	}

	public static NJGMap 上业三三专丝世业世
	{
		 get { } //Length: 391
	}

	public NJGMap() { }

	public static NJGMap get_instance() { }

	public virtual bool get_isMouseOver() { }

	public UISpriteData GetArrowSprite(int 丐丄丈业丆七丆不丕) { }

	public UISpriteData GetSprite(int 丐丄丈业丆七丆不丕) { }

	public UISpriteData GetSpriteBorder(int 丐丄丈业丆七丆不丕) { }

	private void OnDestroy() { }

}
