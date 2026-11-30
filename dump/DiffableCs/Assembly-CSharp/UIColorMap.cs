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

	public Color 丟与丙不丄丞丛丄与(int 丏丛七专三丕丆世一) { }

	public Color 丟与丙不丄丞丛丄与(string 丗丁丈丒丕三丗东丅) { }

}
