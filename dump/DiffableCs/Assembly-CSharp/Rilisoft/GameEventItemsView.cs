namespace Rilisoft;

internal class GameEventItemsView : MonoBehaviour
{
	private IDisposable 世丅丘丁丗三丗丄丗; //Field offset: 0x20
	[SerializeField]
	private UIGrid _grid; //Field offset: 0x28
	private List<GameEventItemData> 不丙丑丆七丐丁丏丂; //Field offset: 0x30
	[SerializeField]
	private UILabel _rewardCountLabel; //Field offset: 0x38
	[SerializeField]
	private UIScrollView _scroll; //Field offset: 0x40
	[SerializeField]
	private GameEventItemGui _viewPrototype; //Field offset: 0x48
	[CompilerGenerated]
	private Action 丞世丙万且三丄丒与; //Field offset: 0x50

	private event Action 丞世丙万且三丄丒与
	{
		[CompilerGenerated]
		private add { } //Length: 158
		[CompilerGenerated]
		private remove { } //Length: 158
	}

	public GameEventItemsView() { }

	private void Awake() { }

	public void Hide() { }

	protected override void OnDisable() { }

	private void OnEnable() { }

	public void SetItems(List<GameEventItemData> 丌丆东丒万丝业丛丘, bool 与丌丈丂七下世下丗 = true) { }

	public void ShowAsReward(Action 专丒上丒七丂一三丅) { }

	[CompilerGenerated]
	private void 丁丕专世三丒丈丕丗(Action 丞丟丟上七丗不下丐) { }

	private void 上丞丕丌丗丝丙丁丝() { }

	[CompilerGenerated]
	private void 丝世丟丂且丝万丛丅(Action 丞丟丟上七丗不下丐) { }

}
