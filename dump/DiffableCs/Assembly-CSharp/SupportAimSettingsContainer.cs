//Type is in global namespace

[CreateAssetMenu(fileName = "FortniteAutoAimSettings", menuName = "Presets/Settings/FortniteAutoAimSettings")]
public class SupportAimSettingsContainer : ScriptableObject, 丆丂丅不世丌丝丂丗
{
	internal class SupportAimSharedSettingsContainer
	{
		[Header("Скорость доворота")]
		[SerializeField]
		public float RotateSpeed; //Field offset: 0x10
		[Header("Размер ректа игрока")]
		[SerializeField]
		public float width; //Field offset: 0x14
		[SerializeField]
		public float height; //Field offset: 0x18
		[Header("Размер ректа помощи в прицеливании")]
		[SerializeField]
		public float helpWidth; //Field offset: 0x1C
		[SerializeField]
		public float helpHeight; //Field offset: 0x20
		[Header("Время до сброса автодоводки при потере цели")]
		[Range(0, 10)]
		public float DropAutoAimTime; //Field offset: 0x24
		[Header("Влияет на плавность автодоводки в ректе помощи - чем меньше числа - тем плавнее")]
		[Range(0, 100)]
		public float velocityFactorChangeSpeed; //Field offset: 0x28
		[Header("Коэффициент поправки скорости доводки во внутреннем ректе")]
		[SerializeField]
		public float playerMult; //Field offset: 0x2C
		[Header("Время через которое помощь в доводке превратится в прилипание")]
		[SerializeField]
		internal float lerpTime; //Field offset: 0x30
		[SerializeField]
		public bool ShowDebugRect; //Field offset: 0x34
		[Header("влияние дистанции на помощь в доводке")]
		[Range(0, 1)]
		[SerializeField]
		public float distanceWeight; //Field offset: 0x38

		public SupportAimSharedSettingsContainer() { }

	}

	[SerializeField]
	private bool useSettingsContainer; //Field offset: 0x18
	[SerializeField]
	private SupportAimSharedSettingsContainer supportAimSharedSettingsContainer; //Field offset: 0x20

	public SupportAimSharedSettingsContainer CurrentSharedContainer
	{
		 get { } //Length: 5
	}

	public SupportAimSharedSettingsContainer DefaultSharedContainer
	{
		 get { } //Length: 5
	}

	public SupportAimSettingsContainer() { }

	public SupportAimSharedSettingsContainer get_CurrentSharedContainer() { }

	public SupportAimSharedSettingsContainer get_DefaultSharedContainer() { }

}
