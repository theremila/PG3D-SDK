//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Sprite")]
[ExecuteInEditMode]
public class UISprite : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private UIAtlas mAtlas; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private string mSpriteName; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private bool mFillCenter; //Field offset: 0x1D8
	protected UISpriteData 丆丝丞丄专业且丄与; //Field offset: 0x1E0
	private bool 世丈丈万万且丒丛丟; //Field offset: 0x1E8

	public UIAtlas 丅且不丗一丗丆丈丞
	{
		 get { } //Length: 8
		 set { } //Length: 685
	}

	public string 不丟丅上丒丄丛丐丆
	{
		 get { } //Length: 8
		 set { } //Length: 183
	}

	public virtual float 与且与丟丘丄丙与世
	{
		 get { } //Length: 139
	}

	public virtual int 丏世丒丝万丙且上一
	{
		 get { } //Length: 287
	}

	[Obsolete("Use 'centerType' instead")]
	public bool 丐丅丏丂世三丒不丏
	{
		 get { } //Length: 11
		 set { } //Length: 52
	}

	public virtual Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 133
	}

	public virtual Vector4 丒且万下且丏三丆丅
	{
		 get { } //Length: 1245
	}

	public virtual Vector4 丕丒不七丛丆丛丆三
	{
		 get { } //Length: 132
	}

	public virtual int 业万丐万丕丘丗丟且
	{
		 get { } //Length: 291
	}

	public virtual bool 业丈与丅专不与下丝
	{
		 get { } //Length: 131
	}

	public bool 丝丗业丘丄丛丈万且
	{
		 get { } //Length: 22
	}

	public UISprite() { }

	public UIAtlas get_atlas() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public bool get_fillCenter() { }

	public bool get_isValid() { }

	public virtual Material get_material() { }

	public virtual int get_minHeight() { }

	public virtual int get_minWidth() { }

	public virtual float get_pixelSize() { }

	public virtual bool get_premultipliedAlpha() { }

	public string get_spriteName() { }

	public UISpriteData GetAtlasSprite() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	public void set_atlas(UIAtlas 丞丟丟上七丗不下丐) { }

	public void set_fillCenter(bool 丞丟丟上七丗不下丐) { }

	public void set_spriteName(string 丞丟丟上七丗不下丐) { }

	protected virtual void 丌丅丆丘万丈七丞三() { }

	protected virtual void 与且下丐丏且丗丛一() { }

	protected void 丑丆且丂丙丕丕上丒(UISpriteData 上丄丗丝丌一丘三丝) { }

}
