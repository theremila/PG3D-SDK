//Type is in global namespace

public class DamageInRadiusEffect : MonoBehaviour
{
	public class WeaponInfoForPoison
	{
		public 丒世丐丟丄且丝丙丛 poisonType; //Field offset: 0x10
		public float poisonTime; //Field offset: 0x14
		public int poisonCount; //Field offset: 0x18
		internal string weaponName; //Field offset: 0x20
		public 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0x28
		public float poisonDamageMultiplier; //Field offset: 0x2C
		public bool isIgnoreIgnoreDamage; //Field offset: 0x30

		internal WeaponInfoForPoison(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丒丝丐世万丛下东丝, float 丙东丌东与丏丄丐丆, int 丟下丁且丅七不世上, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, bool 丞丒下不且七东丂东) { }

	}

	[SerializeField]
	private GameObject surfacedEffectObj; //Field offset: 0x20
	[SerializeField]
	private BaseIsInside _isInside; //Field offset: 0x28
	[SerializeField]
	private Transform surfaceEffectRayStartPoint; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Должен ли эффект от surfacedEffectObj стараться появляться на земле, исключая противников (пример Weapon 1606/1775)")]
	private bool isSurfacingEffectShouldShowOnTheGround; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Должен ли эффект от surfacedEffectObj поворачиваться когда попали в противника, относительно точки попадания (YES - Default)")]
	private bool isSurfacingEffectShouldHaveRotation; //Field offset: 0x39
	private Player_move_c 丘不不上丝丘丛世不; //Field offset: 0x40
	private 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙; //Field offset: 0x48
	private 且业丏与七丘东丝丞 丗一丘丛丏丅上丝丟; //Field offset: 0x4C
	private float 丅不东丏万东世万业; //Field offset: 0x50
	private float 七上丕丒丕业东丐丐; //Field offset: 0x54
	private float 丏丁丌业丒丅业丒丅; //Field offset: 0x58
	private float 丝丁下丗丑一丛下七; //Field offset: 0x5C
	private bool 上丘专业与与世丟且; //Field offset: 0x60
	private float 丁丙七万专丗专一专; //Field offset: 0x64
	private float 丄业丌丂丐世一丏丙; //Field offset: 0x68
	private bool 万东世东东业上丑丈; //Field offset: 0x6C
	private Dictionary<Transform, Single> 丞丑专东丗丂丙业东; //Field offset: 0x70
	private string 丄万上丆与丘且一丆; //Field offset: 0x78
	private int 丈丐丐丕业丗万丘丆; //Field offset: 0x80
	private float 丘丈丌世业丆下丗业; //Field offset: 0x84
	private bool 下丛万丄丈一丗丘丕; //Field offset: 0x88
	private bool 丌丆上丏丕丑不丕专; //Field offset: 0x89
	private bool 丁丈丏丘丂丕丆三七; //Field offset: 0x8A
	private bool 万世丅业丈丞与上与; //Field offset: 0x8B
	private bool 世专丂下不上三万丟; //Field offset: 0x8C
	private WeaponInfoForPoison 一丒丒丅三丑丕丝丑; //Field offset: 0x90
	private bool 不上丝丈七丞丅不丈; //Field offset: 0x98
	private float 业万丁丈丈丌与一丟; //Field offset: 0x9C
	private Player_move_c 丘丕七丘业丕丄丁丆; //Field offset: 0xA0
	private 东与一丈丄丅丒丟丁 丆丄丑丝丙丝不与与; //Field offset: 0xA8
	private List<Transform> 上东与丌丆世下丕丝; //Field offset: 0xB0
	private bool 丂丑上一丆七丕且万; //Field offset: 0xB8
	private bool 丏丌丙丑业丞世丑丞; //Field offset: 0xB9

	public DamageInRadiusEffect() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	internal void 丅丛丝且东丘丞且业(float 丕丝丗七东且不丝下) { }

	internal void 丆丛丑业丞七丈丑三(bool 丑丑丄一丏丈丌丐七, bool 三一丒东丌丞不下丁) { }

	internal void 万东三丗一丑丌丟丛(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丙东丌东与丏丄丐丆, float 丒丝丐世万丛下东丝, int 丟下丁且丅七不世上, float 丏丁丌业丒丅业丒丅, float 丆丝三丈万不丗万丝, float 与丒丘一丌不万万丘, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈, Player_move_c 丂丒丁丂丕丈丑丞丝, bool 丞丒下不且七东丂东) { }

	internal void 万东三丗一丑丌丟丛(丒世丐丟丄且丝丙丛 七上下上丞东不三丛, float 丙东丌东与丏丄丐丆, float 丒丝丐世万丛下东丝, int 丟下丁且丅七不世上, float 丏丁丌业丒丅业丒丅, float 丆丝三丈万不丗万丝, float 与丒丘一丌不万万丘, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈, bool 丞丒下不且七东丂东) { }

	internal void 三下丒丛丄且丅上丝() { }

	internal void 与与丘一七专七万丅(东与一丈丄丅丒丟丁 一丙丈丅丑一世丛丑) { }

	internal void 丏丞且丄丈丕丂丞丄(bool 丞丟丟上七丗不下丐) { }

	internal void 丐业专东丆丙丆丗丒(float 且丗丌东丕东丏三丙, Player_move_c 丘专丑业丏丏丅丁七) { }

	private void 丐丟丐丏丌丑下丂丘() { }

	internal void 丑业丅丗丆且丅丂丗(float 与丆不丁丆丆丄下东, float 三丗三三丆丙丗且不, Player_move_c 丂丒丁丂丕丈丑丞丝) { }

	internal void 丗与一丏万丟三丘丅(int 丟丑东不丟万丒三下) { }

	internal void 世丞万丘丞三丌与七(float 丏丁丌业丒丅业丒丅, float 丆丝三丈万不丗万丝, float 与丒丘一丌不万万丘, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈) { }

	internal void 世丞万丘丞三丌与七(float 丏丁丌业丒丅业丒丅, float 丆丝三丈万不丗万丝, float 与丒丘一丌不万万丘, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈, Player_move_c 丂丒丁丂丕丈丑丞丝) { }

	internal void 丝上上丞世东丛丂下(float 丝丁下丗丑一丛下七, float 丆丝三丈万不丗万丝, float 与丒丘一丌不万万丘, string 丄万上丆与丘且一丆, 丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, 且业丏与七丘东丝丞 世丙与丙丅东丝下丈, Player_move_c 丂丒丁丂丕丈丑丞丝) { }

}
