//Type is in global namespace

internal sealed class SimpleProgressBarWithAnimation : PGBehaviour
{
	public class 七丗丁专丆丅一三丐
	{
		internal int 丞丟丟上七丗不下丐; //Field offset: 0x10
		internal int 丄与丄丅丕世丝丆七; //Field offset: 0x14

		public 七丗丁专丆丅一三丐() { }

		internal void 不丆与丅丟丑七下丝(七丗丁专丆丅一三丐 东丙丘丘万七且专丗) { }

		internal bool 丗丏丁丕一且专专丙(七丗丁专丆丅一三丐 东丙丘丘万七且专丗) { }

		internal void 丕丁丄七东丛东三丒() { }

	}

	public bool showMaxValue; //Field offset: 0x50
	public float animationSpeed; //Field offset: 0x54
	public int initialValue; //Field offset: 0x58
	[SerializeField]
	internal UIWidget mainWidget; //Field offset: 0x60
	[SerializeField]
	private List<UISprite> startFill; //Field offset: 0x68
	[SerializeField]
	private List<UISprite> endFill; //Field offset: 0x70
	[SerializeField]
	private List<UISprite> animatedFill; //Field offset: 0x78
	[SerializeField]
	private List<UIProgressBar> startUIBar; //Field offset: 0x80
	[SerializeField]
	private List<UIProgressBar> endUIBar; //Field offset: 0x88
	[SerializeField]
	private List<UIProgressBar> animatedUIBar; //Field offset: 0x90
	[SerializeField]
	private string progressLocalizationKey; //Field offset: 0x98
	[SerializeField]
	private bool readableProgressNumber; //Field offset: 0xA0
	[SerializeField]
	private List<UILabel> countLabel; //Field offset: 0xA8
	[SerializeField]
	private List<WidgetLayout> widgetLayouts; //Field offset: 0xB0
	[SerializeField]
	private AudioSource fillSound; //Field offset: 0xB8
	[SerializeField]
	private AudioClip fullSound; //Field offset: 0xC0
	[SerializeField]
	private float minPitch; //Field offset: 0xC8
	[SerializeField]
	private float maxPitch; //Field offset: 0xCC
	[SerializeField]
	internal BarFillPoint barFillPoint; //Field offset: 0xD0
	[SerializeField]
	private GameObject fullBarAnimation; //Field offset: 0xD8
	[SerializeField]
	public List<UIRect> rectsToUpdate; //Field offset: 0xE0
	public bool selectOnClick; //Field offset: 0xE8
	private int 丞丕下与丈丙丛丟且; //Field offset: 0xEC
	private int 七丟下丘万与三业七; //Field offset: 0xF0
	private int 丐七丟丞丙丟三下下; //Field offset: 0xF4
	internal Action 七丕丁丅丑丝且世下; //Field offset: 0xF8
	internal Action 丅丑三丘三丆丐丄专; //Field offset: 0x100
	private float 不下丏一丂丈丒丒三; //Field offset: 0x108
	private bool 丟专万丌丕丌丅万丂; //Field offset: 0x10C
	private float 丘不与上一业三丕丗; //Field offset: 0x110
	private float 丝丅丁与世丅三七三; //Field offset: 0x114

	public float 丑丑丕丂丈与丗上丑
	{
		 get { } //Length: 9
	}

	public SimpleProgressBarWithAnimation() { }

	private void Awake() { }

	public float get_AnimatedFillValue() { }

	private void Update() { }

	public void UpdateRects() { }

	private void 七下专万丗丙七东业() { }

	private void 丌丒丕丆丌世丆不丐(int 万与七丕丟丝万丒世, int 丄与丄丅丕世丝丆七) { }

	private void 不丝丒丟丑万丄一丐() { }

	internal void 丑万丞七万丐丈丙丅(int 丐丗万三丗上东丒丛, int 丁丆丌丛与七与丂丛, int 丄与丄丅丕世丝丆七) { }

	internal void 且一丒七丘丁一丞丁() { }

	private void 且丁且万丆丙丆丟丑(string 三上上丒东丘丝一丅) { }

	private void 世丐世丑丐世丆丅丑() { }

	internal void 世丝东七丌丆丂丌丌() { }

	internal void 丙一丈丞上万丑业丝(int 丐丗万三丗上东丒丛, int 丁丆丌丛与七与丂丛, int 丄与丄丅丕世丝丆七, bool 丛丌丏七丙世丑丒丑 = true, bool 丐专不丈丑丒丐丆不 = false) { }

}
