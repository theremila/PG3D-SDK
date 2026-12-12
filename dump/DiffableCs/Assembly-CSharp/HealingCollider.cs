//Type is in global namespace

public class HealingCollider : MonoBehaviour
{
	internal enum 世丂丁东丟上丛丄丗 : int
	{
		None = 0,
		Health = 1,
		Ammo = 2,
		Armor = 3,
	}

	[SerializeField]
	private List<世丂丁东丟上丛丄丗> _listBuffType; //Field offset: 0x20
	public float deltaTime; //Field offset: 0x28
	[Header("настройка для хила или армора указывать от 0 до 1")]
	[SerializeField]
	private float regenerationPercent; //Field offset: 0x2C
	[SerializeField]
	private int ownerCommand; //Field offset: 0x30
	private float 上丕丏丛丆与下东业; //Field offset: 0x34
	private bool 丘丞丘丒上丙一丒业; //Field offset: 0x38
	[SerializeField]
	private AudioClip _clip; //Field offset: 0x40
	private BoxCollider 丙丅丝一一丈丝上下; //Field offset: 0x48
	private BoxIsInside 东下业丒丁丑丂下与; //Field offset: 0x50
	private BoxCollider 丆万不丐世丑丅专丏; //Field offset: 0x58

	public HealingCollider() { }

	private void Awake() { }

	public void RegisterPlayer() { }

	public void UnregisterPlayer() { }

	private void Update() { }

	private void 丌丟东丙下丂丂东丄() { }

	private void 丘丑丗丏丕丛丄丒丆() { }

	private void 丘丙丕丘一丑下与丄() { }

}
