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
	private Player_move_c 丆丁丅丕业丄丝丆丛; //Field offset: 0x78
	private Material 丐万丕一不专丘丈七; //Field offset: 0x80

	public HealthArmorWorldSpace() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	private static float 丒下与丒与丑丁万丆(Player_move_c 一丐丈世丐世丙丙一) { }

}
