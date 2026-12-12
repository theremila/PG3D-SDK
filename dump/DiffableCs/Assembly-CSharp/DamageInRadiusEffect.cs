//Type is in global namespace

public class DamageInRadiusEffect : MonoBehaviour
{
	public class WeaponInfoForPoison
	{
		public 丁不丕三丈下上丏丒 poisonType; //Field offset: 0x10
		public float poisonTime; //Field offset: 0x14
		public int poisonCount; //Field offset: 0x18
		internal string weaponName; //Field offset: 0x20
		public 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x28
		public float poisonDamageMultiplier; //Field offset: 0x2C
		public bool isIgnoreIgnoreDamage; //Field offset: 0x30

		internal WeaponInfoForPoison(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 丕丌世丏业丗丄丑丁, float 七与丌丟丏丌下专丛, int 丒一东丈丏丆下丏且, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, bool 丏不丕丗丕世丗丗与) { }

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
	private Player_move_c 丞丛不且且一丄丞丗; //Field offset: 0x40
	private 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐; //Field offset: 0x48
	private 丆七丂不万万丆与下 丂丛上丁丑丐七丞丝; //Field offset: 0x4C
	private float 丘专专丟不下不业七; //Field offset: 0x50
	private float 下丌业丐丟丈丙万丒; //Field offset: 0x54
	private float 不丞丈丌东丁丁丂丞; //Field offset: 0x58
	private float 丞丕丈丙下万丏丂丁; //Field offset: 0x5C
	private bool 且丅丆东丛丕丑丙丏; //Field offset: 0x60
	private float 且不丐丝丒丙丞丌丒; //Field offset: 0x64
	private float 丐丏业丄丒丗丐丞不; //Field offset: 0x68
	private bool 丗丈业与丝丏丏丁且; //Field offset: 0x6C
	private Dictionary<Transform, Single> 丟一丆三与世与丆丘; //Field offset: 0x70
	private string 一丐丅世丑丑丙丞且; //Field offset: 0x78
	private int 一丈丟丝且丏一丅专; //Field offset: 0x80
	private float 丑一七丕且与七且丂; //Field offset: 0x84
	private bool 一丕丝且丌业丕不业; //Field offset: 0x88
	private bool 丛丆且七丄丆万一东; //Field offset: 0x89
	private bool 丐下一且丁丙专下丗; //Field offset: 0x8A
	private bool 七丟丂七丙丕业不上; //Field offset: 0x8B
	private bool 丐丆丄丝丏丗丝与丑; //Field offset: 0x8C
	private WeaponInfoForPoison 丙业丏丆丞丆丈丘丂; //Field offset: 0x90
	private bool 丁三下丛丝业丈不东; //Field offset: 0x98
	private float 丝丕下丆丝丘下丝三; //Field offset: 0x9C
	private Player_move_c 丄丘丒万丑上七不东; //Field offset: 0xA0
	private 世一世丝三丅丗东丏 丛丂丒丑丘丄丛丘专; //Field offset: 0xA8
	private List<Transform> 丄世与上丙东与丙丈; //Field offset: 0xB0
	private bool 丂丂丅丄丙丂一专丟; //Field offset: 0xB8
	private bool 万丆丅丗业丆丈丗丒; //Field offset: 0xB9

	public DamageInRadiusEffect() { }

	private void Awake() { }

	private void OnDisable() { }

	private void Update() { }

	internal void 丁丐业万丑东丌且下(float 不丆上东丆东丘丆丒, Player_move_c 三万东丏丏丟丏丈丂) { }

	internal void 丁丝东丏万丌七丑万(bool 丟三丘一丂下丑丏世, bool 丌丁丈丘丐丌丞丆业) { }

	private void 丂与一丄下丆丅一业() { }

	internal void 丅一丒丌丐丘丐专丁(bool 丞丟丙丅下万丒丙七) { }

	internal void 万三丙丞丂世丕与丞(float 丞丕丈丙下万丏丂丁, float 丒丑丐丅七丒丛丘上, float 丏一丒上丛丝丏三丌, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丁下丗丏丛丄万不下, Player_move_c 上下业三下丂丝丕不) { }

	internal void 丈丏丏丌七丙丟丞丘(float 丅丌丟丞上丕下东且, float 丌丗与丝丈上东世上, Player_move_c 上下业三下丂丝丕不) { }

	internal void 下丛丛七专丏丌丏不(float 不丞丈丌东丁丁丂丞, float 丒丑丐丅七丒丛丘上, float 丏一丒上丛丝丏三丌, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丁下丗丏丛丄万不下) { }

	internal void 下丛丛七专丏丌丏不(float 不丞丈丌东丁丁丂丞, float 丒丑丐丅七丒丛丘上, float 丏一丒上丛丝丏三丌, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丁下丗丏丛丄万不下, Player_move_c 上下业三下丂丝丕不) { }

	internal void 丒下丙丟丁三丄丁丅(float 丏丆丟一丅东丕东上) { }

	internal void 专丄丐丌丘上一丄丈() { }

	internal void 丕丝且丝东丞上丌三(int 丐丅丙丗与业丌上丅) { }

	internal void 业丗丈丞一丆丛丗一(世一世丝三丅丗东丏 丈丟丝丙上丒丙丅丏) { }

	internal void 业丛专不丘丒上七丁(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 七与丌丟丏丌下专丛, float 丕丌世丏业丗丄丑丁, int 丒一东丈丏丆下丏且, float 不丞丈丌东丁丁丂丞, float 丒丑丐丅七丒丛丘上, float 丏一丒上丛丝丏三丌, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丁下丗丏丛丄万不下, Player_move_c 上下业三下丂丝丕不, bool 丏不丕丗丕世丗丗与) { }

	internal void 业丛专不丘丒上七丁(丁不丕三丈下上丏丒 丝上丑丝专丕丁丕丅, float 七与丌丟丏丌下专丛, float 丕丌世丏业丗丄丑丁, int 丒一东丈丏丆下丏且, float 不丞丈丌东丁丁丂丞, float 丒丑丐丅七丒丛丘上, float 丏一丒上丛丝丏三丌, string 一丐丅世丑丑丙丞且, 下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, 丆七丂不万万丆与下 丁下丗丏丛丄万不下, bool 丏不丕丗丕世丗丗与) { }

}
