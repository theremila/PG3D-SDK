//Type is in global namespace

internal sealed class TemplateEventViewLoader : PGBehaviour
{
	public enum 三丕丟丒丁丝丘丘丗 : int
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
	internal 三丕丟丒丁丝丘丘丗 viewType; //Field offset: 0x50
	[SerializeField]
	internal Transform holder; //Field offset: 0x58
	private TemplateEventView 七丂不丘丙丙丝丆丄; //Field offset: 0x60
	private Stack<TemplateEventView> 丗丂世丒不丕丝一丒; //Field offset: 0x68
	[CompilerGenerated]
	private Action<TemplateEventView> 万丈东丐世一三丕七; //Field offset: 0x70

	internal event Action<TemplateEventView> 万丈东丐世一三丕七
	{
		[CompilerGenerated]
		internal add { } //Length: 172
		[CompilerGenerated]
		internal remove { } //Length: 172
	}

	internal bool 万丙丝丛专丒丈世丅
	{
		internal get { } //Length: 64
	}

	internal TemplateEventView 专丙下丟东七丂丕丕
	{
		internal get { } //Length: 5
	}

	public TemplateEventViewLoader() { }

	public void Back(TemplateEventView 万丁丅丂上不世丂下) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	internal void 七丕丄丆一丈三丁东(Action<TemplateEventView> 丞丟丙丅下万丒丙七) { }

	internal bool 丄业丐丞上丙丂丏与() { }

	private void 万丙丂丄丘与丂丞丐(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, 丄丝七丙丏丐丗下丗 不世世丈丐丂丞丘世, TemplateEventView 丄且且丙上丄专丐业, string 丈专丘丄丈丛东丛丞) { }

	private string 下丞七丙丙丟丌万丌(string 丈专丘丄丈丛东丛丞) { }

	private string 且一三东丂七丅丛丟(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆) { }

	private string 丕丈丟丈丟七丆丅业() { }

	[CompilerGenerated]
	internal void 丕丑丙世丄丄丑丂丆(Action<TemplateEventView> 丞丟丙丅下万丒丙七) { }

	internal bool 世丅专与且万丌丗七(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, 丄丝七丙丏丐丗下丗 不世世丈丐丂丞丘世) { }

	internal bool 世丅专与且万丌丗七(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, Action<TemplateEventView> 丁丏丄丆万丌丁丆丅, 丄丝七丙丏丐丗下丗 不世世丈丐丂丞丘世, bool 丅丏丘丟三丝丞下丘) { }

	private string 丛不丅丝丏丟下万丌(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆, out TemplateEventView 丄且且丙上丄专丐业) { }

	internal TemplateEventView 东丞丕东业一丕业下() { }

}
