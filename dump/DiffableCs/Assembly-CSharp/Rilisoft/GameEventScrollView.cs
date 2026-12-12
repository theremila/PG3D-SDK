namespace Rilisoft;

public class GameEventScrollView : MonoBehaviour
{
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private GameEventItemData _item; //Field offset: 0x20
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
	private string _uid; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventScrollView> 且万丑丑丂丆丐丛且; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x38
	[SerializeField]
	private UILabel _testLabel; //Field offset: 0x40

	public event Action<GameEventScrollView> 且万丑丑丂丆丐丛且
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	private UIBasicSprite 丄丄丑丄丟丌丗丛丙
	{
		private get { } //Length: 204
	}

	public GameEventItemData 世丄丞万上丞丞丄丆
	{
		 get { } //Length: 5
	}

	public string 丙丛七不不丂世业丝
	{
		 get { } //Length: 5
	}

	public GameEventScrollView() { }

	[CompilerGenerated]
	public void add_OnClickAction(Action<GameEventScrollView> 丞丟丙丅下万丒丙七) { }

	public GameEventItemData get_Item() { }

	public string get_Uid() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClickAction(Action<GameEventScrollView> 丞丟丙丅下万丒丙七) { }

	public void SetContainer(GameEventItemData 丌丝丗三与丕丈丐丄, string 三丄丛丛丌丂三丂丏 = "") { }

	private void 丒丁万丄与丕一专丆() { }

	private UIBasicSprite 丘下丛丕下丒丐丗丏() { }

}
