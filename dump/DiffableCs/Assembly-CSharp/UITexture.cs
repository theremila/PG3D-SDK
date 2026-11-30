//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Texture")]
[ExecuteInEditMode]
public class UITexture : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private Rect mRect; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private Texture mTexture; //Field offset: 0x1D8
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Shader mShader; //Field offset: 0x1E8
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private bool mFixedAspect; //Field offset: 0x200
	private int 丞万万丅丕与下与丁; //Field offset: 0x204

	public bool 与丞丘丟丛一下丒丁
	{
		 get { } //Length: 8
		 set { } //Length: 50
	}

	public virtual Material 丒丐丘丞七丅丁丙丛
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public virtual Vector4 丒且万下且丏三丆丅
	{
		 get { } //Length: 896
	}

	public virtual Vector4 丕丒不七丛丆丛丆三
	{
		 get { } //Length: 14
		 set { } //Length: 144
	}

	public virtual bool 业丈与丅专不与下丝
	{
		 get { } //Length: 297
	}

	public virtual Shader 丛三丂一丄丕丙三丙
	{
		 get { } //Length: 231
		 set { } //Length: 389
	}

	public virtual Texture 丛丐丝丁丏丆且丌不
	{
		 get { } //Length: 196
		 set { } //Length: 356
	}

	public Rect 东丐一丈丏丆一丄不
	{
		 get { } //Length: 14
		 set { } //Length: 251
	}

	public UITexture() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public bool get_fixedAspect() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public virtual bool get_premultipliedAlpha() { }

	public virtual Shader get_shader() { }

	public Rect get_uvRect() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(丞丛与丝丒丆上丘不<Vector3> 三丒东专上丌上丌丌, 丞丛与丝丒丆上丘不<Vector2> 业丛与丛丕世丗上丑, 丞丛与丝丒丆上丘不<Color32> 丏丌丞上丆且丂下丁) { }

	public virtual void set_border(Vector4 丞丟丟上七丗不下丐) { }

	public void set_fixedAspect(bool 丞丟丟上七丗不下丐) { }

	public virtual void set_mainTexture(Texture 丞丟丟上七丗不下丐) { }

	public virtual void set_material(Material 丞丟丟上七丗不下丐) { }

	public virtual void set_shader(Shader 丞丟丟上七丗不下丐) { }

	public void set_uvRect(Rect 丞丟丟上七丗不下丐) { }

	protected virtual void 丌丅丆丘万丈七丞三() { }

	private void 世万丄三与业丞丞业() { }

}
