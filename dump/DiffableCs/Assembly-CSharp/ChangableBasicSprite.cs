//Type is in global namespace

public class ChangableBasicSprite
{
	private UISprite chachedSprite; //Field offset: 0x10
	private Nullable<Boolean> m_isSprite; //Field offset: 0x18
	[Header("fields for UISprite")]
	public UIBasicSprite sprite; //Field offset: 0x20
	[Header("unified fields")]
	public Color spriteColor; //Field offset: 0x28
	public string spriteName; //Field offset: 0x38
	[Header("fields for UITexture")]
	public Texture texture; //Field offset: 0x40

	private bool isSprite
	{
		private get { } //Length: 268
	}

	public ChangableBasicSprite() { }

	private bool get_isSprite() { }

	public void 丗三丙丄专丝三丒丝() { }

}
