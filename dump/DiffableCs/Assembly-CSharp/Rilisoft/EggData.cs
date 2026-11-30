namespace Rilisoft;

public class EggData
{
	private Nullable<与丁丈世与丙丛七上> _hatchedType; //Field offset: 0x10
	private long _secs; //Field offset: 0x18
	[Tooltip("уникальный идентификатор")]
	public 丑丒万丈丐丘与丙一 serverID; //Field offset: 0x20
	[Tooltip("выдавать это яйцо в случайной выборке")]
	public bool DropEnabled; //Field offset: 0x24
	[Tooltip("яйцо вылупляется при достижении этой лиги")]
	public RatingLeague League; //Field offset: 0x28
	[Tooltip("Рарность яйца")]
	public EggRarity Rare; //Field offset: 0x2C

	public string Id
	{
		 get { } //Length: 83
	}

	internal int Rating
	{
		internal get { } //Length: 6
	}

	internal int Wins
	{
		internal get { } //Length: 6
	}

	public EggData() { }

	public string get_Id() { }

	internal int get_Rating() { }

	internal int get_Wins() { }

}
