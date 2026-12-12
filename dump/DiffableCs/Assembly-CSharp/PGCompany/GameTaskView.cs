namespace PGCompany;

internal class GameTaskView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<InventoryItemView> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 上丙七丏七丏丂三丅(InventoryItemView x) { }

	}

	[SerializeField]
	private UILabel _descriptionLabel; //Field offset: 0x20
	[SerializeField]
	private UIButton _rewardButton; //Field offset: 0x28
	[SerializeField]
	private GameObject _mark; //Field offset: 0x30
	[SerializeField]
	private UIGrid _gridRewards; //Field offset: 0x38
	[SerializeField]
	private InventoryItemView _rewardViewExapmle; //Field offset: 0x40
	[SerializeField]
	private ProgressBarView _progressBarView; //Field offset: 0x48
	[SerializeField]
	private int _devPercentForIncrementProgress; //Field offset: 0x50
	[SerializeField]
	internal OfferItemType rewardTypeToShow; //Field offset: 0x54
	[SerializeField]
	internal List<OfferItemType> rewardTypeToIgnore; //Field offset: 0x58
	[SerializeField]
	internal bool removeBBCode; //Field offset: 0x60
	private 丄丌丈丄丘与业丕丄 丒丙丁世丈一不世专; //Field offset: 0x68
	private List<InventoryItemView> 丄东丙丁丄丒丞丂丑; //Field offset: 0x70
	private Nullable<Color> 丒且丝丕丗丘一丈丅; //Field offset: 0x78

	public GameTaskView() { }

	public void U_DevComplete() { }

	public void U_DevIncrement() { }

	public void U_GiveReward() { }

	private void 七下丘专丐丕上丒上() { }

	internal void 丒丁万丄与丕一专丆() { }

	[CompilerGenerated]
	private bool 丝丌丛与不丂丒丂丞(上丕丂业丈丐七丆上 丛丟丆丅丆丞丟丗丁) { }

	internal void 丞且丕不三不丝与业(丄丌丈丄丘与业丕丄 丒丘丙丘丏丒丕丒丐, Nullable<Color> 丒且丝丕丗丘一丈丅 = null) { }

}
