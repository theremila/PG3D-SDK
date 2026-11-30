//Type is in global namespace

public class HealingCollider : MonoBehaviour
{
	internal enum 上丟业丙丄丆不丂东 : int
	{
		None = 0,
		Health = 1,
		Ammo = 2,
		Armor = 3,
	}

	[SerializeField]
	private List<上丟业丙丄丆不丂东> _listBuffType; //Field offset: 0x20
	public float deltaTime; //Field offset: 0x28
	[Header("настройка для хила или армора указывать от 0 до 1")]
	[SerializeField]
	private float regenerationPercent; //Field offset: 0x2C
	[SerializeField]
	private int ownerCommand; //Field offset: 0x30
	private float 丐一万丝丆丆丟丗三; //Field offset: 0x34
	private bool 丝丗丐丑丙且丒丕与; //Field offset: 0x38
	[SerializeField]
	private AudioClip _clip; //Field offset: 0x40
	private BoxCollider 丕丈丞丝丝丞丆丌且; //Field offset: 0x48
	private BoxIsInside 丌丑丛丟丅下丗丆丈; //Field offset: 0x50
	private BoxCollider 下与且世丐丄七丌丌; //Field offset: 0x58

	public HealingCollider() { }

	private void Awake() { }

	public void RegisterPlayer() { }

	public void UnregisterPlayer() { }

	private void Update() { }

	private void 万丒丅丅万丑丒丕丑() { }

	private void 下东丌丟丌丘丄丘世() { }

	private void 丑三丁业三丛丙丕与() { }

}
