//Type is in global namespace

internal sealed class TemplateEventBuildingView : PGBehaviour
{
	public sealed class TemplateEventBuildingProgressEntry
	{
		public string name; //Field offset: 0x10
		public List<GameObject> objectList; //Field offset: 0x18

		public TemplateEventBuildingProgressEntry() { }

	}

	internal enum 丈丈东下丐丕丌一丏 : int
	{
		None = 0,
		Sequential = 1,
		Accumulative = 2,
		UnlockProgress = 3,
	}

	[CompilerGenerated]
	private sealed class 下丅不业丆不丕丑丌
	{
		public 且丏丕上丗丝下三丞 tag; //Field offset: 0x10
		public 丐三一万丒专丕七业 lockParams; //Field offset: 0x18

		public 下丅不业丆不丕丑丌() { }

		internal bool 丑与丛丏下一万丑丟(七一东丅丛丞东不丙 x) { }

	}

	[SerializeField]
	private List<TemplateEventBuildingProgressEntry> buildingProgressEntries; //Field offset: 0x50
	[SerializeField]
	private 丈丈东下丐丕丌一丏 buildingType; //Field offset: 0x58
	private 丛万丏东丑丒丏专丘 丛业专与一丕丌丙与; //Field offset: 0x60

	internal 丛万丏东丑丒丏专丘 丌且不丄丘丌不下上
	{
		internal get { } //Length: 5
	}

	public TemplateEventBuildingView() { }

	private void OnEnable() { }

	private void 三丄丕丟丕三业丞丝() { }

	internal 丛万丏东丑丒丏专丘 丗丅丑丏七专业业丆() { }

	internal void 丙一丈丞上万丑业丝(丛万丏东丑丒丏专丘 丑专一丁上不丑丛三) { }

}
