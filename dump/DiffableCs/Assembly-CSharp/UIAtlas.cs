//Type is in global namespace

[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<UISpriteData> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int 丛丄三丏丛东丈一七(UISpriteData s1, UISpriteData s2) { }

	}

	private class Sprite
	{
		public string name; //Field offset: 0x10
		public Rect outer; //Field offset: 0x18
		public Rect inner; //Field offset: 0x28
		public bool rotated; //Field offset: 0x38
		public float paddingLeft; //Field offset: 0x3C
		public float paddingRight; //Field offset: 0x40
		public float paddingTop; //Field offset: 0x44
		public float paddingBottom; //Field offset: 0x48

		public bool hasPadding
		{
			 get { } //Length: 57
		}

		public Sprite() { }

		public bool get_hasPadding() { }

	}

	private enum 丆丈世丂丙丘与丗一 : int
	{
		Pixels = 0,
		TexCoords = 1,
	}

	[HideInInspector]
	[SerializeField]
	private Material material; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	private List<UISpriteData> mSprites; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	private float mPixelSize; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	private UIAtlas mReplacement; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	private 丆丈世丂丙丘与丗一 mCoordinates; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<Sprite> sprites; //Field offset: 0x48
	private int 丞万万丅丕与下与丁; //Field offset: 0x50
	private Dictionary<String, Int32> 且丙丞与七与丙丆丒; //Field offset: 0x58

	public List<UISpriteData> 丁丅丁丛万丅丅下三
	{
		 get { } //Length: 166
		 set { } //Length: 141
	}

	public UIAtlas 七丈七万丐与世且丄
	{
		 get { } //Length: 5
		 set { } //Length: 398
	}

	public Texture 丅东不丄与丕丗一丌
	{
		 get { } //Length: 195
	}

	public float 与且与丟丘丄丙与世
	{
		 get { } //Length: 130
		 set { } //Length: 182
	}

	public Material 世东不丟不丕丆万丏
	{
		 get { } //Length: 129
		 set { } //Length: 262
	}

	public bool 业丈与丅专不与下丝
	{
		 get { } //Length: 347
	}

	public UIAtlas() { }

	public static bool CheckIfRelated(UIAtlas 丛一丑三一下丌世与, UIAtlas 丆丅专一丑世丕丞丟) { }

	public float get_pixelSize() { }

	public bool get_premultipliedAlpha() { }

	public UIAtlas get_replacement() { }

	public List<UISpriteData> get_spriteList() { }

	public Material get_spriteMaterial() { }

	public Texture get_texture() { }

	public 丞丛与丝丒丆上丘不<String> GetListOfSprites() { }

	public 丞丛与丝丒丆上丘不<String> GetListOfSprites(string 丘丁丗世丐下丕丄一) { }

	public string GetRandomSprite(string 丕丕世与世丌丟丛一) { }

	public UISpriteData GetSprite(string 丐下丄丆丏世丁一一) { }

	public void MarkAsChanged() { }

	public void MarkSpriteListAsChanged() { }

	public void set_pixelSize(float 丞丟丟上七丗不下丐) { }

	public void set_replacement(UIAtlas 丞丟丟上七丗不下丐) { }

	public void set_spriteList(List<UISpriteData> 丞丟丟上七丗不下丐) { }

	public void set_spriteMaterial(Material 丞丟丟上七丗不下丐) { }

	public void SortAlphabetically() { }

	private bool 丌万七丑与丞丘世下(UIAtlas 丅且不丗一丗丆丈丞) { }

	private bool 与七丆不上上丄丗万() { }

}
