//Type is in global namespace

internal sealed class BonusItem : MonoBehaviour
{
	public bool isActive; //Field offset: 0x20
	public bool isPickedUp; //Field offset: 0x21
	public 丐下丏丘三丙上三三 playerPicked; //Field offset: 0x28
	public AudioClip[] itemSounds; //Field offset: 0x30
	public GameObject[] itemMdls; //Field offset: 0x38
	private bool 丑丐东且不丁上丛丛; //Field offset: 0x40
	private bool 丛专丆丏上丒丙丆丌; //Field offset: 0x41
	private bool 不丆丂丝且丆一与丒; //Field offset: 0x42
	public 且丂丄且丈丂丂丆丒 type; //Field offset: 0x44
	public double expireTime; //Field offset: 0x48
	public bool isTimeBonus; //Field offset: 0x50
	public int mySpawnNumber; //Field offset: 0x54
	public int myIndex; //Field offset: 0x58
	private Transform 丐世上丕万丝上丐世; //Field offset: 0x60
	[SerializeField]
	private float _timeForHideBonuse; //Field offset: 0x68
	private float 万丌丞下不丐上与丄; //Field offset: 0x6C
	[SerializeField]
	private GameObject _particleHideEffect; //Field offset: 0x70

	public BonusItem() { }

	public void ActivateBonus(且丂丄且丈丂丂丆丒 丐丄丈业丆七丆不丕, Vector3 上丁丄东专丅丂丏下, double 丝东丟丕丛丘丌丑丅, int 丒丑不不与丐丌丆世, int 东三丑丗丟丟丑丘与) { }

	private void Awake() { }

	public void DeactivateBonus() { }

	public void PickupBonus(丐下丏丘三丙上三三 一丐丈世丐世丙丙一) { }

	public void UpdateBonus() { }

	private void 丂丑丟丂丌三东丂丁(bool 专丙丏丒不三三三与 = true) { }

}
