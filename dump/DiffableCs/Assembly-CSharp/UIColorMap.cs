//Type is in global namespace

[CreateAssetMenu(fileName = "NewColorMap", menuName = "UI/Color Map")]
public class UIColorMap : ScriptableObject
{
	internal struct Entry
	{
		public string state; //Field offset: 0x0
		public Color color; //Field offset: 0x8

	}

	public Entry[] entries; //Field offset: 0x18

	public UIColorMap() { }

	public Color 不业专丆世丄世七七(int 东三丑丗丟丟丑丘与) { }

	public Color 不业专丆世丄世七七(string 丒丕三丗七且丑丄且) { }

}
