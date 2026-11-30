namespace PGCompany;

[CreateAssetMenu(fileName = "HIWFeature", menuName = "Rilisoft/SO/HIW Feature")]
public class HIWFeatureSettings : ScriptableObject
{
	internal class Item
	{
		public Texture image; //Field offset: 0x10
		public Texture imageAlpha; //Field offset: 0x18
		public string textKey; //Field offset: 0x20

		public Item() { }

	}

	[Header("Background")]
	public Color bgColor; //Field offset: 0x18
	public Color bgGradColor; //Field offset: 0x28
	public Color rays1Color; //Field offset: 0x38
	public Color rays2Color; //Field offset: 0x48
	public Color rays3Color; //Field offset: 0x58
	public Color rays4Color; //Field offset: 0x68
	public Texture bgPattern; //Field offset: 0x78
	[Header("Content")]
	public string headerKey; //Field offset: 0x80
	public Item item1; //Field offset: 0x88
	public Item item2; //Field offset: 0x90
	public Item item3; //Field offset: 0x98
	public Item item4; //Field offset: 0xA0
	public string descriptionKey; //Field offset: 0xA8
	public GameObject ruleFx; //Field offset: 0xB0

	public HIWFeatureSettings() { }

	public static bool 丄丏与丟业丂万上丝(Item 丟丑东不丟万丒三下) { }

}
