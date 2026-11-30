//Type is in global namespace

public class RoyaleCustomizationItemDesigner : MonoBehaviour
{
	public CategoryNames Category; //Field offset: 0x20
	[Header("С единицы")]
	public int LevelOpen; //Field offset: 0x24
	public string Lkey; //Field offset: 0x28
	public ItemRarity Rariry; //Field offset: 0x30
	public bool IsIgnoreArmory; //Field offset: 0x34

	public RoyaleCustomizationItemDesigner() { }

}
