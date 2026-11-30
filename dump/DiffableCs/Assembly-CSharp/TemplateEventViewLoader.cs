//Type is in global namespace

internal sealed class TemplateEventViewLoader : PGBehaviour
{
	public enum 丛丌业上丘丙丙丌丙 : int
	{
		None = 0,
		Main = 1,
		Info = 2,
		Notification = 3,
		LobbyButton = 4,
		LobbyView = 5,
		LobbyViewAdditional_1 = 6,
		LobbyViewAdditional_2 = 7,
	}

	[SerializeField]
	internal 丛丌业上丘丙丙丌丙 viewType; //Field offset: 0x50
	[SerializeField]
	internal Transform holder; //Field offset: 0x58
	private TemplateEventView 丞丈丛不丅东丕丁不; //Field offset: 0x60
	private Stack<TemplateEventView> 专丗三东不丕七丅丁; //Field offset: 0x68
	[CompilerGenerated]
	private Action<TemplateEventView> 世丒且丈专丌一丆丄; //Field offset: 0x70

	internal event Action<TemplateEventView> 世丒且丈专丌一丆丄
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal bool 一丆下丁丏一丗丕上
	{
		internal get { } //Length: 64
	}

	internal TemplateEventView 丄丂不三与丌丒丙丅
	{
		internal get { } //Length: 5
	}

	public TemplateEventViewLoader() { }

	public void Back(TemplateEventView 丌丞丄且与丑丅丏丁) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private string 丅下一不丏上丌丈丘(string 丟丅上丕丟丌世丛丐) { }

	internal bool 上丞丘丒丑下与业世() { }

	private void 丌上不丑万丙丙丛下(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, 与丗且七丌一丐丗丅 上世丆一丞丘丛丏丆, TemplateEventView 丕下丐万丂业上七七, string 丟丅上丕丟丌世丛丐) { }

	internal TemplateEventView 丑丆不丑丝上丏业不() { }

	private string 专万丛丂丄万专丛丕() { }

	private string 且丝丛专丛丅丕丏丅(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三) { }

	private string 世丝丝上丗上丗丗丅(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, out TemplateEventView 丕下丐万丂业上七七) { }

	[CompilerGenerated]
	internal void 丘不东业与丄丙丗丞(Action<TemplateEventView> 丞丟丟上七丗不下丐) { }

	internal bool 丙一丈丞上万丑业丝(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, 与丗且七丌一丐丗丅 上世丆一丞丘丛丏丆) { }

	internal bool 丙一丈丞上万丑业丝(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三, Action<TemplateEventView> 丗丆七丏丅七丘丙丙, 与丗且七丌一丐丗丅 上世丆一丞丘丛丏丆, bool 万丁丞丗丕丑一丙丁) { }

	[CompilerGenerated]
	internal void 丞不与丟丛丒丈业丐(Action<TemplateEventView> 丞丟丟上七丗不下丐) { }

}
