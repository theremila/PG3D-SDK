//Type is in global namespace

public class AGSScore
{
	public AGSPlayer player; //Field offset: 0x10
	public int rank; //Field offset: 0x18
	public string scoreString; //Field offset: 0x20
	public long scoreValue; //Field offset: 0x28

	public AGSScore() { }

	public static List<AGSScore> fromArrayList(ArrayList list) { }

	public static AGSScore fromHashtable(Hashtable scoreHashTable) { }

	public virtual string ToString() { }

}
