//Type is in global namespace

internal sealed class WidgetAndGridLayout : PGBehaviour
{
	internal enum 丁七丙丆丙三丟丘丞 : int
	{
		None = 0,
		Layout = 1,
		Grid = 2,
	}

	[SerializeField]
	internal UIWidget widget; //Field offset: 0x50
	[SerializeField]
	internal WidgetLayout mainLayout; //Field offset: 0x58
	[SerializeField]
	private MiniPoolMonoBehaviour layoutsPool; //Field offset: 0x60
	[SerializeField]
	private MiniPoolMonoBehaviour gridsPool; //Field offset: 0x68
	private List<UIWidget> 不丈业七不不丆万丌; //Field offset: 0x70
	private List<WidgetLayoutHolder> 丆丘业丟三丁丝丑专; //Field offset: 0x78
	private List<GridLayoutHolder> 七东丟丆上丗丛丌丕; //Field offset: 0x80
	private WidgetLayoutHolder 丏一丁丛世万世业且; //Field offset: 0x88
	private GridLayoutHolder 丄丒东一丒与丐东东; //Field offset: 0x90

	public WidgetAndGridLayout() { }

	internal void 与下丁下业一东丈丘() { }

	internal void 专丛与丝七东丛不一() { }

	internal void 丞七专丒丐丂丐万不(UIWidget 丁万丙丕丘丛且丑丐, 丁七丙丆丙三丟丘丞 丑丁业丑万丈七丙丕) { }

}
