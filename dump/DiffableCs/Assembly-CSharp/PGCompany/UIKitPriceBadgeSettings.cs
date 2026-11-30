namespace PGCompany;

[CreateAssetMenu(fileName = "PriceBadgeSize", menuName = "Rilisoft/SO/UI Kit/Price Badge Size")]
public class UIKitPriceBadgeSettings : ScriptableObject
{
	public int iconSize; //Field offset: 0x18
	public int fontSize; //Field offset: 0x1C
	public int height; //Field offset: 0x20
	public float spacing; //Field offset: 0x24

	public UIKitPriceBadgeSettings() { }

}
