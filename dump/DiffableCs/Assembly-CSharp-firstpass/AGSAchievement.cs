//Type is in global namespace

public class AGSAchievement
{
	public string title; //Field offset: 0x10
	public string id; //Field offset: 0x18
	public string description; //Field offset: 0x20
	public float progress; //Field offset: 0x28
	public int pointValue; //Field offset: 0x2C
	public bool isHidden; //Field offset: 0x30
	public bool isUnlocked; //Field offset: 0x31
	public int position; //Field offset: 0x34
	public DateTime dateUnlocked; //Field offset: 0x38

	public AGSAchievement() { }

	public static AGSAchievement fromHashtable(Hashtable hashtable) { }

	public static AGSAchievement GetBlankAchievement() { }

	private static DateTime getTimefromEpochTime(long javaTimeStamp) { }

	public virtual string ToString() { }

}
