namespace Rilisoft;

public class GameEventScrollView : MonoBehaviour
{
	[SerializeField]
	[七世与丄专丌丁七东]
	private GameEventItemData _item; //Field offset: 0x20
	[SerializeField]
	[七世与丄专丌丁七东]
	private string _uid; //Field offset: 0x28
	[CompilerGenerated]
	private Action<GameEventScrollView> 丌专丙下丛丐丗丘万; //Field offset: 0x30
	[SerializeField]
	private UIBasicSprite _itemTexture; //Field offset: 0x38
	[SerializeField]
	private UILabel _testLabel; //Field offset: 0x40

	public event Action<GameEventScrollView> 丌专丙下丛丐丗丘万
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public string 丂丁丑万一丞丏丞丈
	{
		 get { } //Length: 5
	}

	private UIBasicSprite 上丒丒丙万与七丛丐
	{
		private get { } //Length: 204
	}

	public GameEventItemData 丗丕一且丕丂一专丟
	{
		 get { } //Length: 5
	}

	public GameEventScrollView() { }

	[CompilerGenerated]
	public void add_OnClickAction(Action<GameEventScrollView> 丞丟丟上七丗不下丐) { }

	public GameEventItemData get_Item() { }

	public string get_Uid() { }

	private void OnClick() { }

	[CompilerGenerated]
	public void remove_OnClickAction(Action<GameEventScrollView> 丞丟丟上七丗不下丐) { }

	public void SetContainer(GameEventItemData 丙七丕丂丘丈丕丆丟, string 丟丝万丏丟丑丈丗业 = "") { }

	private void 三丄丕丟丕三业丞丝() { }

	private UIBasicSprite 丒丟七丐丑丒丘三丞() { }

}
