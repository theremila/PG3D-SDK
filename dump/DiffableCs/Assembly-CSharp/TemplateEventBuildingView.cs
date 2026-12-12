//Type is in global namespace

internal sealed class TemplateEventBuildingView : PGBehaviour
{
	public sealed class TemplateEventBuildingProgressEntry
	{
		public string name; //Field offset: 0x10
		public List<GameObject> objectList; //Field offset: 0x18

		public TemplateEventBuildingProgressEntry() { }

	}

	[CompilerGenerated]
	private sealed class 不丞丆丗丞丒丂专丟
	{
		public 下丏丘丌丑东丞丅东 tag; //Field offset: 0x10
		public 丞丅丑丙丅丄丛丞丁 lockParams; //Field offset: 0x18

		public 不丞丆丗丞丒丂专丟() { }

		internal bool 丙七丒下专业丕丕丝(与万丒丆丟丏丂丘万 x) { }

	}

	internal enum 丑丁丛不丗丑业丏丐 : int
	{
		None = 0,
		Sequential = 1,
		Accumulative = 2,
		UnlockProgress = 3,
	}

	[SerializeField]
	private List<TemplateEventBuildingProgressEntry> buildingProgressEntries; //Field offset: 0x50
	[SerializeField]
	private 丑丁丛不丗丑业丏丐 buildingType; //Field offset: 0x58
	private 三下丒丞丗丛丒下丘 专七丂丅一丏丗七东; //Field offset: 0x60

	internal 三下丒丞丗丛丒下丘 丏丌下丆专世上丕业
	{
		internal get { } //Length: 5
	}

	public TemplateEventBuildingView() { }

	private void OnEnable() { }

	private void 丒丁万丄与丕一专丆() { }

	internal 三下丒丞丗丛丒下丘 丗不丐不丝与上专丙() { }

	internal void 世丅专与且万丌丗七(三下丒丞丗丛丒下丘 业丞丐东丝丌七七丆) { }

}
