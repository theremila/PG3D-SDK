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

		internal bool 一世丏丙丑一丅丑丒(GameEventItem i) { }

		internal bool 三世且丝丟东一丛与(GameEventItem i) { }

		internal float 且丅丑丘丁丂丟不丄(GameEventItem item) { }

	}

	private List<GameEventItem> _allItems; //Field offset: 0x10
	private GameEventItem _choisedItem; //Field offset: 0x18
	[SerializeField]
	[丐丂丅东东丂丂丄丆]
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

	public 丙七丞七丈上丗世专 DropCategory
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

	public GameEventItemContainer(GameEventItemContainerData 上丗丝万七丅丏万且) { }

	public List<GameEventItem> get_AllItems() { }

	public bool get_AnyItemAvailableToDrop() { }

	public List<GameEventItem> get_AvailableToDropItems() { }

	public GameEventItemContainerContentType get_ContentType() { }

	public 丙七丞七丈上丗世专 get_DropCategory() { }

	public float get_DropChance() { }

	public GameEventContainerDropType get_DropType() { }

	public int get_Id() { }

	public Nullable<Single> get_PityWeight() { }

	public virtual string ToString() { }

	public void 丆东丂三丝丆丄丏丒(GameEventItemContainerData 上丗丝万七丅丏万且) { }

	public GameEventItem 不丝不丈丁一丏七世() { }

	public void 丛丈丛丈丟丘东丕一() { }

}
