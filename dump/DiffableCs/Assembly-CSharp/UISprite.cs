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
	protected UISpriteData 三丟丛丙丄专不三世; //Field offset: 0x1E0
	private bool 丘丗丆丈丌丏丆万丌; //Field offset: 0x1E8

	public virtual bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 131
	}

	public virtual int 一丙不上三东业丗丙
	{
		 get { } //Length: 287
	}

	public UIAtlas 七丏三上丛丗丒下丁
	{
		 get { } //Length: 8
		 set { } //Length: 685
	}

	public virtual Vector4 丄业丕万上丙专丗丘
	{
		 get { } //Length: 1245
	}

	public virtual float 丅万丛丟专丕丘丐丐
	{
		 get { } //Length: 139
	}

	public virtual Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 133
	}

	public virtual int 丗丏丑东三丐丛丆丏
	{
		 get { } //Length: 291
	}

	public bool 丕与丈一丘且丁丗丛
	{
		 get { } //Length: 22
	}

	public string 丕东丟专且丁丒丁丑
	{
		 get { } //Length: 8
		 set { } //Length: 183
	}

	[Obsolete("Use 'centerType' instead")]
	public bool 丙三丄丗丟丝丒丞上
	{
		 get { } //Length: 11
		 set { } //Length: 52
	}

	public virtual Vector4 业万丗三三万丒不一
	{
		 get { } //Length: 132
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

	public virtual void OnFill(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	public void set_atlas(UIAtlas 丞丟丙丅下万丒丙七) { }

	public void set_fillCenter(bool 丞丟丙丅下万丒丙七) { }

	public void set_spriteName(string 丞丟丙丅下万丒丙七) { }

	protected void 丁丝三三丟丘丞万世(UISpriteData 不丂丌丆专万丄三丑) { }

	protected virtual void 丅丞丒万丛业丟专专() { }

	protected virtual void 世丆丑丛丗丒丅丁三() { }

}
