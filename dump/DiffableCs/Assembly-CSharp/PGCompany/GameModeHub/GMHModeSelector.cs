namespace PGCompany.GameModeHub;

internal sealed class GMHModeSelector : SelectableButtonController
{
	[CompilerGenerated]
	private sealed class 不丞丆丗丞丒丂专丟
	{
		public 三丅丈业丁专丟丟丄 modeToSelect; //Field offset: 0x10
		public 下丕丈与丅且东丄丟 category; //Field offset: 0x18

		public 不丞丆丗丞丒丂专丟() { }

		internal bool 丁专七上丛不上丌万(GMHModeTab x) { }

		internal bool 丄上丕丁且丛丞不不(GMHModeTab x) { }

		internal bool 下专且业丝丏丁丕丛(GMHModeTab x) { }

		internal bool 与丗且丆东丈丏下三(GMHModeTab x) { }

	}

	[SerializeField]
	private MiniPoolMonoBehaviour tabsPool; //Field offset: 0x68
	[SerializeField]
	private ScrollViewHelper scrollHelper; //Field offset: 0x70
	[SerializeField]
	private List<UIRect> rectsToUpdate; //Field offset: 0x78
	private List<GMHModeTab> 不丛世丆不丑丐万丂; //Field offset: 0x80
	internal Action<万丌丘丂三与丒不丂> 世丝丐万丌丗丑丕丛; //Field offset: 0x88
	private 下丕丈与丅且东丄丟 丑丈丘丞丅丑丂丒且; //Field offset: 0x90

	internal 三丅丈业丁专丟丟丄 世丙东业与专丟丙万
	{
		internal get { } //Length: 169
	}

	public GMHModeSelector() { }

	private void 万丆丞丁丝丂丘上丄() { }

	internal 三丅丈业丁专丟丟丄 下东世丂丄丟万丟七() { }

	private void 专丞丁东与专不丄丏() { }

	internal void 世丅专与且万丌丗七(下丕丈与丅且东丄丟 丗一专丁不丘下丞东, 三丅丈业丁专丟丟丄 丞丁一丘专丌上丐丘) { }

}
