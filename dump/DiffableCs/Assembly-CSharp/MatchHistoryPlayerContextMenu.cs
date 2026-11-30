//Type is in global namespace

public class MatchHistoryPlayerContextMenu : ContextMenuBase
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ContextMenuItemBase, Boolean> <>9__9_0; //Field offset: 0x8
		public static Func<ContextMenuItemBase, Boolean> <>9__12_0; //Field offset: 0x10
		public static Func<ContextMenuItemBase, Boolean> <>9__13_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丆东丂丞专世且丄业(ContextMenuItemBase x) { }

		internal bool 丛丘东七丙丟丆上专(ContextMenuItemBase x) { }

		internal bool 丟丛丞上上业业丗与(ContextMenuItemBase x) { }

	}

	[SerializeField]
	private UISprite _frame; //Field offset: 0x38
	[SerializeField]
	private int _itemHeight; //Field offset: 0x40
	[SerializeField]
	private int _itemSpace; //Field offset: 0x44
	[SerializeField]
	private UITable _table; //Field offset: 0x48
	private Transform 与丒一丌丘丌东丈专; //Field offset: 0x50
	public string Target; //Field offset: 0x58
	public MatchHistoryPlayerView TargetView; //Field offset: 0x60
	public Transform pointerLeft; //Field offset: 0x68
	public Transform pointerRight; //Field offset: 0x70

	public MatchHistoryPlayerContextMenu() { }

	public virtual void Close() { }

	public void Refresh() { }

	public virtual void Show(Transform 下丑丞丛丛丏世丐丆, Vector3 丑丌且丆丛丞与丌丒) { }

	public void UpdateRoleChangingItems() { }

	private void 丞丙三丁丆世丆且丂(GameObject 下丑丞丛丛丏世丐丆) { }

}
