namespace PGCompany.Clans;

public class ChooseLogoClanCreate : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<ChooseLogoItem> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 世三丏且丝丞丆业丏(ChooseLogoItem x) { }

	}

	[CompilerGenerated]
	private sealed class 与丄丅丑下七不丐丞
	{
		public ChooseLogoItem item; //Field offset: 0x10

		public 与丄丅丑下七不丐丞() { }

		internal bool 丐丛丆丞上丆东丗东(ChooseLogoItem x) { }

	}

	[SerializeField]
	private GameObject _gridItemExample; //Field offset: 0x50
	[SerializeField]
	private UIGrid _itemsGrid; //Field offset: 0x58
	private readonly List<ChooseLogoItem> 三下三丐丄丘上东丒; //Field offset: 0x60
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x68
	private Action<ChooseLogoItem, Int32> 丂万丁丞不丏丈丘丝; //Field offset: 0x70

	public ChooseLogoClanCreate() { }

	public void AddLogoItem(Texture 七丒丘与丄丏丆七丄) { }

	public void AddLogoItems(List<Texture2D> 丈丛丅不且丑丝丙丄) { }

	private void Awake() { }

	public void Clear() { }

	public void Close() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Open(Action<ChooseLogoItem, Int32> 丏万丌丈丈丐丁丂丑) { }

	public void U_Close() { }

	public void U_ItemClick(ChooseLogoItem 世丅丐丆丘业丂丒丂) { }

}
