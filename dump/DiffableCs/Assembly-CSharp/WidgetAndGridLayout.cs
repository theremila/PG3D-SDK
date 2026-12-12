//Type is in global namespace

internal sealed class WidgetAndGridLayout : PGBehaviour
{
	internal enum 丒丆丟下丆丟丅丏不 : int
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
	private List<UIWidget> 丈丗一丗东不下丅丘; //Field offset: 0x70
	private List<WidgetLayoutHolder> 三且丘丙不世专丒丆; //Field offset: 0x78
	private List<GridLayoutHolder> 下与丁丅专且一下丌; //Field offset: 0x80
	private WidgetLayoutHolder 东丅丞丕一专业东丏; //Field offset: 0x88
	private GridLayoutHolder 丆一世丆七丛丄丒丐; //Field offset: 0x90

	public WidgetAndGridLayout() { }

	internal void 丒万丄丟丌一丅丙丏(UIWidget 丝丅上且丂七丝丅上, 丒丆丟下丆丟丅丏不 丈丘与丆专丘业丝一) { }

	internal void 专丞丁东与专不丄丏() { }

	internal void 且丑三丒万不丌上一() { }

}
