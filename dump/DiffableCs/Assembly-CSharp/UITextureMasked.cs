//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Texture Alphamasked")]
[ExecuteInEditMode]
public class UITextureMasked : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private Rect mRect; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private Texture mTexture; //Field offset: 0x1D8
	[HideInInspector]
	[SerializeField]
	private Texture mTextureAlpha; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x1E8
	[HideInInspector]
	[SerializeField]
	private Shader mShader; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; //Field offset: 0x1F8
	[HideInInspector]
	[SerializeField]
	private bool mFixedAspect; //Field offset: 0x208
	private int 丗丙不世东世万丈一; //Field offset: 0x20C
	public bool isOfferTexture; //Field offset: 0x210

	public bool 一丈丂丕丑与丑丐丝
	{
		 get { } //Length: 8
		 set { } //Length: 50
	}

	public virtual bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 297
	}

	public virtual Vector4 丄业丕万上丙专丗丘
	{
		 get { } //Length: 896
	}

	public virtual Texture 丆东专丁丅丈丛丐专
	{
		 get { } //Length: 196
		 set { } //Length: 376
	}

	public virtual Shader 万专丝丌丙东丅专丌
	{
		 get { } //Length: 231
		 set { } //Length: 389
	}

	public virtual Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 8
		 set { } //Length: 200
	}

	public virtual Vector4 业万丗三三万丒不一
	{
		 get { } //Length: 14
		 set { } //Length: 144
	}

	public Rect 丝丄丌丞与丄且丅丆
	{
		 get { } //Length: 14
		 set { } //Length: 251
	}

	public virtual Texture 丝丝丒且丈丙丛东丑
	{
		 get { } //Length: 196
		 set { } //Length: 356
	}

	public UITextureMasked() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public bool get_fixedAspect() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public virtual bool get_premultipliedAlpha() { }

	public virtual Shader get_shader() { }

	public virtual Texture get_textureAlpha() { }

	public Rect get_uvRect() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	public virtual void set_border(Vector4 丞丟丙丅下万丒丙七) { }

	public void set_fixedAspect(bool 丞丟丙丅下万丒丙七) { }

	public virtual void set_mainTexture(Texture 丞丟丙丅下万丒丙七) { }

	public virtual void set_material(Material 丞丟丙丅下万丒丙七) { }

	public virtual void set_shader(Shader 丞丟丙丅下万丒丙七) { }

	public virtual void set_textureAlpha(Texture 丞丟丙丅下万丒丙七) { }

	public void set_uvRect(Rect 丞丟丙丅下万丒丙七) { }

	protected virtual void 丌丑丒丑丗丗万丘丏() { }

	protected virtual void 世丆丑丛丗丒丅丁三() { }

}
