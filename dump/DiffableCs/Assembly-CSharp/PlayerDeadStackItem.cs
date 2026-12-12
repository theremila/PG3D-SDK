//Type is in global namespace

public class PlayerDeadStackItem : MonoBehaviour
{
	public class DeadTypeSetting
	{
		[SerializeField]
		internal int typeDeadIndex; //Field offset: 0x10
		[SerializeField]
		internal 下业丏丗丅丁丞丁丂 typeDead; //Field offset: 0x14
		[SerializeField]
		private PlayerDeadModelController deadModel; //Field offset: 0x18
		[SerializeField]
		private PlayerDeadModelController deadModelForLowDevice; //Field offset: 0x20
		[SerializeField]
		[Tooltip("Текстура растворения")]
		internal Texture dissolveTex; //Field offset: 0x28
		[SerializeField]
		[Tooltip("Размер линии растворения")]
		internal float dissolveLineSize; //Field offset: 0x30
		[SerializeField]
		[Tooltip("Цвет растворения")]
		internal Color dissolveColor; //Field offset: 0x34
		[SerializeField]
		[Tooltip("Скорость растворения")]
		internal float dissolveSpeed; //Field offset: 0x44
		[SerializeField]
		[Tooltip("Время растворения")]
		internal float dissolveTime; //Field offset: 0x48
		[SerializeField]
		[Tooltip("Время перед растворением")]
		internal float waitTimeBeforeDissolve; //Field offset: 0x4C
		[SerializeField]
		[Tooltip("Начальное значение растворения")]
		internal float dissolveStartValue; //Field offset: 0x50
		[SerializeField]
		[Tooltip("Текстур скина")]
		internal Texture skinTexture; //Field offset: 0x58
		[SerializeField]
		[Tooltip("Заполнить, если нужно включать дополнительные партиклы")]
		internal ParticleSystem particles; //Field offset: 0x60
		[SerializeField]
		[Tooltip("Цвет партикля")]
		internal Color particlesColor; //Field offset: 0x68
		[Header("Настройки физики")]
		[SerializeField]
		internal float impulseForceMultiplier; //Field offset: 0x78
		[SerializeField]
		internal Vector3 forceDirection; //Field offset: 0x7C
		[SerializeField]
		internal float impulseTorqueMultiplier; //Field offset: 0x88
		[SerializeField]
		internal Vector3 torqueAxis; //Field offset: 0x8C
		[SerializeField]
		internal bool isGravity; //Field offset: 0x98
		[SerializeField]
		internal bool isKinematic; //Field offset: 0x99

		internal PlayerDeadModelController DeadModel
		{
			internal get { } //Length: 144
		}

		internal DeadTypeSetting(下业丏丗丅丁丞丁丂 丕与丒七万丛下丕丐, Color 丆丝丘一不丏丈丘丘) { }

		internal PlayerDeadModelController get_DeadModel() { }

		internal float 三丁万一丗丝万丗丛() { }

		internal float 丕上东丝丞世不丁丅() { }

	}

	[SerializeField]
	private DeadTypeSetting[] deathTypeSettings; //Field offset: 0x20
	private Transform 三一丐丈七丝丑丗东; //Field offset: 0x28
	private DeadTypeSetting 丈丐专丗丂与丐丟丄; //Field offset: 0x30
	[CompilerGenerated]
	private bool <丑丈七世丘丑一专丂>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private RoyaleAvatar <专丞丆业三丑丁上丝>k__BackingField; //Field offset: 0x40

	internal bool 丒丛丘丅丛丏与丆七
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal RoyaleAvatar 丛丁丅上一万丙丕丐
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlayerDeadStackItem() { }

	private void Awake() { }

	private void Update() { }

	internal void 一丄丈且丐东不丅专(bool 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void 丁一东万丈丝丅丁专(RoyaleAvatar 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal bool 丌三丕上丕丙丏丕丁() { }

	internal void 与上丒丐丏丟丆且且(Vector3 丌丅与丙丈三丟不三, Vector3 丙丟丙三丁丈七丁丆, Vector3 丘丑七东东世一丞丛, Quaternion 下上丑丝丘丌且丈不, int 丕与丒七万丛下丕丐, bool 丅丞丏丙丅丝丆丌东, Texture 世业丞丌丝丈丆丂丕, string 一丐丅世丑丑丙丞且, RoyaleAvatar 世丁业世与丆丒万专 = null) { }

	[CompilerGenerated]
	internal RoyaleAvatar 世丟丕三丁丑丞业丛() { }

	[CompilerGenerated]
	private void 丘丒世东丙且七丁丅(bool 丞丟丙丅下万丒丙七) { }

	internal Vector3 东丐丘丘丙丑丆丏上() { }

}
