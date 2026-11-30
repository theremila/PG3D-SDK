//Type is in global namespace

public class XsollaBrowserRenderer : XsollaBrowserBaseModule, IXsollaBrowserRender
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		public XsollaBrowserRenderer <>4__this; //Field offset: 0x10
		public Texture2D texture; //Field offset: 0x18
		public Action<Texture2D> callback; //Field offset: 0x20

		public <>c__DisplayClass12_0() { }

		internal void <IXsollaBrowserRender.To>b__0(Byte[] data) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public XsollaBrowserRenderer <>4__this; //Field offset: 0x10
		public Action<Sprite> callback; //Field offset: 0x18

		public <>c__DisplayClass14_0() { }

		internal void <IXsollaBrowserRender.To>b__0(Texture2D texture) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public XsollaBrowserRenderer <>4__this; //Field offset: 0x10
		public SpriteRenderer spriteRenderer; //Field offset: 0x18
		public Action<SpriteRenderer> callback; //Field offset: 0x20

		public <>c__DisplayClass15_0() { }

		internal void <IXsollaBrowserRender.To>b__0(Sprite sprite) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public XsollaBrowserRenderer <>4__this; //Field offset: 0x10
		public Action<Int32, Int32> callback; //Field offset: 0x18

		public <>c__DisplayClass16_0() { }

		internal void <IXsollaBrowserRender.SetResolution>b__0(int _width, int _height) { }

	}

	private int Width; //Field offset: 0x40
	private int Height; //Field offset: 0x44
	private Texture2D loadedTexture; //Field offset: 0x48
	private Sprite loadedSprite; //Field offset: 0x50

	public XsollaBrowserRenderer() { }

	private void DeleteSprite(Sprite sprite) { }

	private void DeleteTexture(Texture2D texture) { }

	private Sprite FetchSprite(Sprite sprite, Texture2D texture) { }

	private void FetchTexture(ref Texture2D texture, Byte[] data, int Width, int Height) { }

	private Texture2D GetTexture() { }

	private override void IXsollaBrowserRender.SetResolution(int width, int height, Action<Int32, Int32> callback) { }

	private override void IXsollaBrowserRender.To(Texture2D texture, Action<Texture2D> callback) { }

	private override void IXsollaBrowserRender.To(Action<Texture2D> callback) { }

	private override void IXsollaBrowserRender.To(Action<Sprite> callback) { }

	private override void IXsollaBrowserRender.To(SpriteRenderer spriteRenderer, Action<SpriteRenderer> callback) { }

	protected virtual void Log(string message, int lineNumber = 0, string caller = null) { }

	private void ModifyImage(SpriteRenderer spriteRenderer, Sprite sprite) { }

	protected virtual void OnDestroy() { }

}
