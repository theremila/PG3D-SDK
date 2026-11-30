//Type is in global namespace

public class PrivateMessageItem : AbstractMessageItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<FriendPrevInChatItem> <>9__21_0; //Field offset: 0x8
		public static Action<FriendPrevInChatItem> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void 与下三丁不专丏丗丛(FriendPrevInChatItem x) { }

		internal void 丑丄不丗丙下丒上且(FriendPrevInChatItem x) { }

	}

	internal enum 一丘与丗东丂丏与东 : int
	{
		None = 0,
		PrivateFriend = 1,
		PrivateClan = 2,
		Clan = 3,
	}

	public bool isSquadChat; //Field offset: 0x48
	[Header("Your message obj")]
	public GameObject yourFonSprite; //Field offset: 0x50
	public UILabel yourMessageLabel; //Field offset: 0x58
	public UILabel yourTimeLabel; //Field offset: 0x60
	public UISprite yourSmileSprite; //Field offset: 0x68
	public UIWidget yourWidget; //Field offset: 0x70
	[Header("Other message obj")]
	public GameObject otherFonSprite; //Field offset: 0x78
	public UILabel otherMessageLabel; //Field offset: 0x80
	public UILabel otherTimeLabel; //Field offset: 0x88
	public UISprite otherSmileSprite; //Field offset: 0x90
	public UIWidget otherWidget; //Field offset: 0x98
	public 一丘与丗东丂丏与东 SelectTypeChat; //Field offset: 0xA0

	public PrivateMessageItem() { }

	private void Awake() { }

	public virtual void SetBackground(丞一丈丄专与丘且不 丗丏且上七丑丂丒专) { }

	public virtual void SetFon(bool 丌丐上丟三丐丛丕丛) { }

	public virtual void SetWidth(int 丘丒下丛丒丂丅丄丐) { }

	private void Start() { }

	private void Update() { }

	private void 丄丒丘专不丛丒丕三() { }

	private void 万丅专丅专丌丄下东() { }

	private void 与丞不与上万丟丘丆() { }

	private void 世丄丁丂业丕丛丁丙() { }

}
