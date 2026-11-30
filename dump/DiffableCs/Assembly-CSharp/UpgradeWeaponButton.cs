//Type is in global namespace

public class UpgradeWeaponButton : MonoBehaviour
{
	public PriceContainer price; //Field offset: 0x20
	public UILabel level; //Field offset: 0x28
	public UISprite levelBackground; //Field offset: 0x30
	public UILabel efficiency; //Field offset: 0x38
	public GameObject freeUpContainer; //Field offset: 0x40
	public UILabel freeUpsLeft; //Field offset: 0x48

	public UpgradeWeaponButton() { }

}
