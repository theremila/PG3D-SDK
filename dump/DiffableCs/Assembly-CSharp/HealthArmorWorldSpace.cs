//Type is in global namespace

[RequireComponent(typeof(WeaponSounds))]
internal sealed class HealthArmorWorldSpace : PGBehaviour
{
	[SerializeField]
	private Renderer renderer; //Field offset: 0x50
	[SerializeField]
	private int targetMatIndex; //Field offset: 0x58
	[SerializeField]
	private string rendererPropertyName; //Field offset: 0x60
	[SerializeField]
	private WeaponSounds weaponSounds; //Field offset: 0x68
	[SerializeField]
	private bool isLerpOn; //Field offset: 0x70
	[SerializeField]
	private float lerpSpeed; //Field offset: 0x74
	private Player_move_c 万丑与上七丌丟丗丄; //Field offset: 0x78
	private Material 一丏丅东丄业丅丕丘; //Field offset: 0x80

	public HealthArmorWorldSpace() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	private static float 丕丅丝东不丏东丌万(Player_move_c 丝丆丈丌丟丄丑下丌) { }

}
