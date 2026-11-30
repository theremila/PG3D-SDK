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

		internal void 不丅专丌丏东丈丆万(InventoryItemView x) { }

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
	private 丂丟丟一七丄丌且丘 丝不丌业东三且丏丕; //Field offset: 0x68
	private List<InventoryItemView> 丌丄丄丂不不世东丒; //Field offset: 0x70
	private Nullable<Color> 丞专丙丈丄丟丟丌丟; //Field offset: 0x78

	public GameTaskView() { }

	public void U_DevComplete() { }

	public void U_DevIncrement() { }

	public void U_GiveReward() { }

	internal void 三丄丕丟丕三业丞丝() { }

	internal void 三丌丟不下下丏下丑(丂丟丟一七丄丌且丘 一专丂丏丝丞与不丐, Nullable<Color> 丞专丙丈丄丟丟丌丟 = null) { }

	private void 上丞世丏丌丑丏丞且() { }

	[CompilerGenerated]
	private bool 东下丛丈丝丂丅东不(丂七丙丟丛东丄丑丑 丈丞丗丞丞丂世丆丒) { }

}
