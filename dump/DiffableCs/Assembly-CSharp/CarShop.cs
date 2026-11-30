//Type is in global namespace

public class CarShop : MonoBehaviour
{
	public string ShopAnimationClipName; //Field offset: 0x20
	public Animation Animation; //Field offset: 0x28
	public Transform PlayerPoint; //Field offset: 0x30
	[Header("Поправки позиции в магазине")]
	public float ShopYOffsetRight; //Field offset: 0x38
	public float ShopXOffsetUp; //Field offset: 0x3C
	[HideInInspector]
	public Quaternion InitialRotation; //Field offset: 0x40

	public CarShop() { }

	private void Awake() { }

}
