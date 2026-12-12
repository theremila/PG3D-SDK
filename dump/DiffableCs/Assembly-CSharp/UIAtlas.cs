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

		internal int 万世业丕三下丑七丄(UISpriteData s1, UISpriteData s2) { }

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

	private enum 丏业丐丞丄丐上三丘 : int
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
	private 丏业丐丞丄丐上三丘 mCoordinates; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	private List<Sprite> sprites; //Field offset: 0x48
	private int 丗丙不世东世万丈一; //Field offset: 0x50
	private Dictionary<String, Int32> 丑丅丅世丙丑七丕丝; //Field offset: 0x58

	public bool 一丏丞下丛丒丐一丅
	{
		 get { } //Length: 347
	}

	public float 丅万丛丟专丕丘丐丐
	{
		 get { } //Length: 130
		 set { } //Length: 182
	}

	public Texture 丈丐丑业丘东丆不丒
	{
		 get { } //Length: 195
	}

	public Material 上丕丂上世七万丌专
	{
		 get { } //Length: 129
		 set { } //Length: 262
	}

	public List<UISpriteData> 丌七且丐丈一丒丅丄
	{
		 get { } //Length: 166
		 set { } //Length: 141
	}

	public UIAtlas 不专且丈业丗丛丙丈
	{
		 get { } //Length: 5
		 set { } //Length: 398
	}

	public UIAtlas() { }

	public static bool CheckIfRelated(UIAtlas 专丈且七世丐不三丕, UIAtlas 丂业上丁七丆丐七且) { }

	public float get_pixelSize() { }

	public bool get_premultipliedAlpha() { }

	public UIAtlas get_replacement() { }

	public List<UISpriteData> get_spriteList() { }

	public Material get_spriteMaterial() { }

	public Texture get_texture() { }

	public 专丒三丂丘丞三三丂<String> GetListOfSprites() { }

	public 专丒三丂丘丞三三丂<String> GetListOfSprites(string 丁丒一丟三丒下丛专) { }

	public string GetRandomSprite(string 丌丏一丁丞与且丟丟) { }

	public UISpriteData GetSprite(string 丞七专万丞丐一三丒) { }

	public void MarkAsChanged() { }

	public void MarkSpriteListAsChanged() { }

	public void set_pixelSize(float 丞丟丙丅下万丒丙七) { }

	public void set_replacement(UIAtlas 丞丟丙丅下万丒丙七) { }

	public void set_spriteList(List<UISpriteData> 丞丟丙丅下万丒丙七) { }

	public void set_spriteMaterial(Material 丞丟丙丅下万丒丙七) { }

	public void SortAlphabetically() { }

	private bool 丙东丗丂上上且丅丆() { }

	private bool 丙东丝一三丗丟三东(UIAtlas 七丏三上丛丗丒下丁) { }

}
