//Type is in global namespace

internal sealed class BonusItem : MonoBehaviour
{
	public bool isActive; //Field offset: 0x20
	public bool isPickedUp; //Field offset: 0x21
	public 丆与丘万丌丒丒丌丁 playerPicked; //Field offset: 0x28
	public AudioClip[] itemSounds; //Field offset: 0x30
	public GameObject[] itemMdls; //Field offset: 0x38
	private bool 丁世与丟丁丒丆万丁; //Field offset: 0x40
	private bool 丑丏丗丑丙且与七丘; //Field offset: 0x41
	private bool 业万三丅丐丂丏丘不; //Field offset: 0x42
	public 丛丈丐万丄丝丟七上 type; //Field offset: 0x44
	public double expireTime; //Field offset: 0x48
	public bool isTimeBonus; //Field offset: 0x50
	public int mySpawnNumber; //Field offset: 0x54
	public int myIndex; //Field offset: 0x58
	private Transform 三上丁丗丒上七丏丗; //Field offset: 0x60
	[SerializeField]
	private float _timeForHideBonuse; //Field offset: 0x68
	private float 丘丕与丗业丒万丛且; //Field offset: 0x6C
	[SerializeField]
	private GameObject _particleHideEffect; //Field offset: 0x70

	public BonusItem() { }

	public void ActivateBonus(丛丈丐万丄丝丟七上 专万丁丌且丌万丟丘, Vector3 三三丟丝丕丝上丕专, double 丞丒业下三东丒业与, int 一丂下丏丅丌丙丑丆, int 丏丛七专三丕丆世一) { }

	private void Awake() { }

	public void DeactivateBonus() { }

	public void PickupBonus(丆与丘万丌丒丒丌丁 丝丆丈丌丟丄丑下丌) { }

	public void UpdateBonus() { }

	private void 丑丆丟一丌且丑丗世(bool 且三丆丈丙丏东丏业 = true) { }

}
