namespace PGCompany;

[CreateAssetMenu(fileName = "ButtonSize", menuName = "Rilisoft/SO/UI Kit/Button Size")]
public class UIKitButtonSizeSettings : ScriptableObject
{
	public int height; //Field offset: 0x18
	public int minWidth; //Field offset: 0x1C
	public int paddingX; //Field offset: 0x20
	public int gap; //Field offset: 0x24
	public int gapRow; //Field offset: 0x28
	public int iconSize; //Field offset: 0x2C
	public int currencySize; //Field offset: 0x30
	public int timerHeight; //Field offset: 0x34
	public int labelFont; //Field offset: 0x38
	public int smallLabelFont; //Field offset: 0x3C
	[Tooltip("Индекс размера PriceBadge: 0=XS, 1=S, 2=M, 3=L, 4=XL")]
	public int priceSizeIndex; //Field offset: 0x40

	public UIKitButtonSizeSettings() { }

}
