namespace PGCompany;

[CreateAssetMenu(fileName = "ButtonColor", menuName = "Rilisoft/SO/UI Kit/Button Color")]
public class UIKitButtonColorSettings : ScriptableObject
{
	[Tooltip("Спрайт подложки из GameAtlas, например green_btn")]
	public string spriteName; //Field offset: 0x18
	public Color labelColor; //Field offset: 0x20
	public bool labelOutline; //Field offset: 0x30
	public Color labelOutlineColor; //Field offset: 0x34
	[Tooltip("Красный цвет числа цены, как у disabled кнопки в Figma")]
	public bool priceNotEnough; //Field offset: 0x44

	public UIKitButtonColorSettings() { }

}
