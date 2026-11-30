//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Map")]
[ExecuteInEditMode]
public class NJGMap : NJGMapBase
{
	private static NJGMap 丐不丂丘丂丝丕丒丆; //Field offset: 0x0
	public UIAtlas atlas; //Field offset: 0x1A8
	public UISpriteData defaultSprite; //Field offset: 0x1B0
	public UICamera uiCam; //Field offset: 0x1B8

	public virtual bool 上专丆一专与丕下丗
	{
		 get { } //Length: 187
	}

	public static NJGMap 下万丝丛业丁一丕丁
	{
		 get { } //Length: 391
	}

	public NJGMap() { }

	public static NJGMap get_instance() { }

	public virtual bool get_isMouseOver() { }

	public UISpriteData GetArrowSprite(int 专万丁丌且丌万丟丘) { }

	public UISpriteData GetSprite(int 专万丁丌且丌万丟丘) { }

	public UISpriteData GetSpriteBorder(int 专万丁丌且丌万丟丘) { }

	private void OnDestroy() { }

}
