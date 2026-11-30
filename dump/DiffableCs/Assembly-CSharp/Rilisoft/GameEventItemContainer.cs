namespace Rilisoft;

public class GameEventItemContainer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GameEventItem, Boolean> <>9__19_0; //Field offset: 0x8
		public static Func<GameEventItem, Boolean> <>9__21_0; //Field offset: 0x10
		public static Func<GameEventItem, Single> <>9__24_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool 丄丝丂丆丟不世丐下(GameEventItem i) { }

		internal bool 不丈且丒丒与东丑丐(GameEventItem i) { }

		internal float 丙世东丝丞丅丌万上(GameEventItem item) { }

	}

	private List<GameEventItem> _allItems; //Field offset: 0x10
	private GameEventItem _choisedItem; //Field offset: 0x18
	[SerializeField]
	[七世与丄专丌丁七东]
	private GameEventItemContainerData _data; //Field offset: 0x20

	public List<GameEventItem> AllItems
	{
		 get { } //Length: 5
	}

	public bool AnyItemAvailableToDrop
	{
		 get { } //Length: 273
	}

	public List<GameEventItem> AvailableToDropItems
	{
		 get { } //Length: 300
	}

	public GameEventItemContainerContentType ContentType
	{
		 get { } //Length: 26
	}

	public 万东丞丆丕丙且丞丟 DropCategory
	{
		 get { } //Length: 26
	}

	public float DropChance
	{
		 get { } //Length: 28
	}

	public GameEventContainerDropType DropType
	{
		 get { } //Length: 26
	}

	public int Id
	{
		 get { } //Length: 26
	}

	public Nullable<Single> PityWeight
	{
		 get { } //Length: 27
	}

	public GameEventItemContainer(GameEventItemContainerData 丗不专下丒丗丞丝丄) { }

	public List<GameEventItem> get_AllItems() { }

	public bool get_AnyItemAvailableToDrop() { }

	public List<GameEventItem> get_AvailableToDropItems() { }

	public GameEventItemContainerContentType get_ContentType() { }

	public 万东丞丆丕丙且丞丟 get_DropCategory() { }

	public float get_DropChance() { }

	public GameEventContainerDropType get_DropType() { }

	public int get_Id() { }

	public Nullable<Single> get_PityWeight() { }

	public virtual string ToString() { }

	public GameEventItem 丁专一丄世丄丈丄专() { }

	public void 丕丁丄七东丛东三丒() { }

	public void 丕七世东丌上不专不(GameEventItemContainerData 丗不专下丒丗丞丝丄) { }

}
