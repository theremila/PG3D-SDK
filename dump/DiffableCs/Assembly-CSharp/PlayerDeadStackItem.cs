//Type is in global namespace

public class PlayerDeadStackItem : MonoBehaviour
{
	public class DeadTypeSetting
	{
		[SerializeField]
		internal int typeDeadIndex; //Field offset: 0x10
		[SerializeField]
		internal 丞丗丄丛七丘世世丕 typeDead; //Field offset: 0x14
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

		internal DeadTypeSetting(丞丗丄丛七丘世世丕 一丟丙丂丂丈丁丑丙, Color 丂世世与上丌丈不丞) { }

		internal PlayerDeadModelController get_DeadModel() { }

		internal float 丙丏丟与丑世且丁丅() { }

		internal float 业丟丟丗丕丌丘七丙() { }

	}

	[SerializeField]
	private DeadTypeSetting[] deathTypeSettings; //Field offset: 0x20
	private Transform 丆丁丞专丙丈丂丌丑; //Field offset: 0x28
	private DeadTypeSetting 丐一不一东丑七丈丑; //Field offset: 0x30
	[CompilerGenerated]
	private bool <业丘丑专丟丑丒丆丗>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private RoyaleAvatar <专丅三丈丟丕东丗世>k__BackingField; //Field offset: 0x40

	internal RoyaleAvatar 且万丒业丌万丁丑丙
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool 丘三丒三丁丛丆业下
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public PlayerDeadStackItem() { }

	private void Awake() { }

	private void Update() { }

	internal Vector3 七专丏丅丁东丞丏三() { }

	internal void 万丘丌丟不丛丛丑丂(bool 丞丟丟上七丗不下丐) { }

	internal void 丐且一丒丁丁丐丅业(Vector3 丝不丗丙丏丌万丌丂, Vector3 丗业丞专丂丕丘三丆, Vector3 丕丂丕专丟与世丄丗, Quaternion 丒七丂专东丝丄丛与, int 一丟丙丂丂丈丁丑丙, bool 丌丒业丘丙丈七丗三, Texture 丏专三丂上丞丕丒丕, string 丄万上丆与丘且一丆, RoyaleAvatar 丗丙丟丏一丂丙七三 = null) { }

	[CompilerGenerated]
	private void 丗丏丅七丞丈丛丄丙(bool 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 业丑丈业丗东丌且丑(RoyaleAvatar 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	internal bool 东丄丟丒丕丏丏万丌() { }

	[CompilerGenerated]
	internal RoyaleAvatar 丞丏丄业丌业丘丟专() { }

}
