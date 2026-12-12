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

		internal void 万丒世东丟丕下丝丞(FriendPrevInChatItem x) { }

		internal void 丈一且丝丁上丏下丘(FriendPrevInChatItem x) { }

	}

	internal enum 丒下且丂丅万丕丘丗 : int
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
	public 丒下且丂丅万丕丘丗 SelectTypeChat; //Field offset: 0xA0

	public PrivateMessageItem() { }

	private void Awake() { }

	public virtual void SetBackground(丁东与上丈七世上一 七丏与七丆丐丞丞下) { }

	public virtual void SetFon(bool 丘丌三丝丆丙一专丈) { }

	public virtual void SetWidth(int 丗丅不丝万丝丂丁上) { }

	private void Start() { }

	private void Update() { }

	private void 丂与丙丞丂丆三丂万() { }

	private void 丆丘丙一丘丙业丗丘() { }

	private void 丗丁丄且丌丈丑丈上() { }

	private void 丟丐丘东丈丟万丆丄() { }

}
