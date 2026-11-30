namespace PGCompany;

internal class BankCellColorsSetterData
{
	[SerializeField]
	internal int ForReal; //Field offset: 0x10
	[SerializeField]
	internal List<UIBasicSprite> Sprites; //Field offset: 0x18
	[SerializeField]
	internal List<Color> Colors; //Field offset: 0x20

	public BankCellColorsSetterData() { }

}
