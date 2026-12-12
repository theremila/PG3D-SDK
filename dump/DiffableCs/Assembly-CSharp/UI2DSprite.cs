//Type is in global namespace

[AddComponentMenu("NGUI/UI/NGUI Unity2D Sprite")]
[ExecuteInEditMode]
public class UI2DSprite : UIBasicSprite
{
	[HideInInspector]
	[SerializeField]
	private Sprite mSprite; //Field offset: 0x1C8
	[HideInInspector]
	[SerializeField]
	private Material mMat; //Field offset: 0x1D0
	[HideInInspector]
	[SerializeField]
	private Shader mShader; //Field offset: 0x1D8
	[HideInInspector]
	[SerializeField]
	private Vector4 mBorder; //Field offset: 0x1E0
	[HideInInspector]
	[SerializeField]
	private bool mFixedAspect; //Field offset: 0x1F0
	[HideInInspector]
	[SerializeField]
	private float mPixelSize; //Field offset: 0x1F4
	public Sprite nextSprite; //Field offset: 0x1F8
	private int 丗丙不世东世万丈一; //Field offset: 0x200

	public virtual bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 209
	}

	public virtual Vector4 丄业丕万上丙专丗丘
	{
		 get { } //Length: 1505
	}

	public virtual float 丅万丛丟专丕丘丐丐
	{
		 get { } //Length: 9
	}

	public Sprite 丅且丙一丑丏丟丕丂
	{
		 get { } //Length: 8
		 set { } //Length: 178
	}

	public virtual Texture 丆东专丁丅丈丛丐专
	{
		 get { } //Length: 207
	}

	public virtual Shader 万专丝丌丙东丅专丌
	{
		 get { } //Length: 231
		 set { } //Length: 220
	}

	public virtual Material 丑业三丛丞丝丑丈三
	{
		 get { } //Length: 8
		 set { } //Length: 175
	}

	public virtual Vector4 业万丗三三万丒不一
	{
		 get { } //Length: 14
		 set { } //Length: 144
	}

	public UI2DSprite() { }

	public virtual Vector4 get_border() { }

	public virtual Vector4 get_drawingDimensions() { }

	public virtual Texture get_mainTexture() { }

	public virtual Material get_material() { }

	public virtual float get_pixelSize() { }

	public virtual bool get_premultipliedAlpha() { }

	public virtual Shader get_shader() { }

	public Sprite get_sprite2D() { }

	public virtual void MakePixelPerfect() { }

	public virtual void OnFill(专丒三丂丘丞三三丂<Vector3> 丌丝不丞丌一丛且世, 专丒三丂丘丞三三丂<Vector2> 丒丕丐丗丞丗东丙丛, 专丒三丂丘丞三三丂<Color32> 丂东丕七七且丅业丐) { }

	public virtual void set_border(Vector4 丞丟丙丅下万丒丙七) { }

	public virtual void set_material(Material 丞丟丙丅下万丒丙七) { }

	public virtual void set_shader(Shader 丞丟丙丅下万丒丙七) { }

	public void set_sprite2D(Sprite 丞丟丙丅下万丒丙七) { }

	protected virtual void 世丆丑丛丗丒丅丁三() { }

}
