//Type is in global namespace

internal sealed class AmmoUpdaterWorldSpace : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GameObject, Boolean> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丗丈不丗丈丙上丕七(GameObject obj, bool active) { }

	}

	private enum 丘丑丕世丁下丕丝丒 : int
	{
		N_LAST_BULLETS = 0,
		PERCENTAGE = 1,
	}

	[CompilerGenerated]
	private sealed class 丟丟丆丝上上丄丝丌 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float delay; //Field offset: 0x20
		public AmmoUpdaterWorldSpace <>4__this; //Field offset: 0x28
		public int ammoInClip; //Field offset: 0x30
		public int curAmmoInBack; //Field offset: 0x34
		public int maxAmmoInClip; //Field offset: 0x38

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丟丟丆丝上上丄丝丌(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private static readonly int 丆丙业七丑专丛且丞; //Field offset: 0x0
	[SerializeField]
	[Tooltip("используется ли текст")]
	private bool isUseText; //Field offset: 0x50
	[SerializeField]
	[Tooltip("компонент текста для отображения пуль")]
	private TextMesh textMesh; //Field offset: 0x58
	[SerializeField]
	[Tooltip("показывать ли общее оставшееся количество патронов, например при выключенном будет показывать 5, при включенном 5/30 ")]
	private bool textMeshShowBackpack; //Field offset: 0x60
	[SerializeField]
	[Tooltip("используется ли слайдер")]
	private bool isUseSlider; //Field offset: 0x61
	[SerializeField]
	[Tooltip("MeshRenderer слайдера. Сам слайдер должен быть квадом, на котором висит материал с текстурой градиента и шейдером Cubic/Universal, в шейдере должен быть активен alpha clip. При настройке в префабе следует покрутить alpha threshold, чтобы убедиться что слайдер двигается в нужную сторону")]
	private MeshRenderer sliderMesh; //Field offset: 0x68
	[SerializeField]
	[Tooltip("использовать ли выключаемые пули")]
	private bool isUseBullets; //Field offset: 0x70
	[SerializeField]
	[Tooltip("пытаться ли показывать честные пули")]
	private bool isFairBullets; //Field offset: 0x71
	[SerializeField]
	[Tooltip("список Renderer’ов пуль, порядок важен, чем выше объект в списке тем позже выключается")]
	private Renderer[] bulletRenderers; //Field offset: 0x78
	[SerializeField]
	[Tooltip("выключать вместе с Renderer’ами из Bullet Renderers все их дочерние Renderer’ы (например, эффекты). При включении обратно дочерние Renderer’ы возвращаются в исходное состояние из префаба")]
	private bool isDisableChildRenderers; //Field offset: 0x80
	[SerializeField]
	[Tooltip("список GameObject’ов пуль, порядок важен, чем выше объект в списке тем позже выключается")]
	private bool isUseBulletObjects; //Field offset: 0x81
	[SerializeField]
	private GameObject[] bulletObjects; //Field offset: 0x88
	[SerializeField]
	[Tooltip("компонент animation который хранит все анимации пушек, должен быть заполнен если используются пули")]
	private Animation animation; //Field offset: 0x90
	[SerializeField]
	[Tooltip("во время перезарядки лента должна полностью уходить за пределы экрана, а возвращаться уже полная. Это значение в секундах определяет, через какое время после начала анимации перезарядки включатся пули. Выставить так чтобы это не было заметно.")]
	private float ClipUpdateDelay; //Field offset: 0x98
	[SerializeField]
	[Tooltip("то же самое, что предыдущее, но работает если есть отдельная анимация для пустой ленты")]
	private float EmptyClipUpdateDelay; //Field offset: 0x9C
	[SerializeField]
	private 丘丑丕世丁下丕丝丒 bulletCalculationMethod; //Field offset: 0xA0
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0xA4
	private bool 丄业专丘三东一丘丂; //Field offset: 0xA5
	private WeaponSounds 世丆丒万丞七丏丐丕; //Field offset: 0xA8
	private readonly Dictionary<Renderer, KeyValuePair`2<Renderer, Boolean>[]> 丘丈三丙七丙不丝世; //Field offset: 0xB0
	private bool 丅丌一东丟丅丈丂丑; //Field offset: 0xB8
	private bool 丄东丈丈丕业一丙丕; //Field offset: 0xB9

	private bool 丕丁下世丁丑丑上丙
	{
		private get { } //Length: 223
	}

	private static AmmoUpdaterWorldSpace() { }

	public AmmoUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	private void 一丛丝丘一丆丄丁丐(Renderer 丘丅专三不丂丗且三, bool 丄丌万一专丁丆丕丄) { }

	[IteratorStateMachine(typeof(丟丟丆丝上上丄丝丌))]
	private IEnumerator 丅丒丝七专丒丗专丄(float 丄专丄世与与丆丏丙, int 丕七东丒丟万丆丟丘, int 且丛东丄世世丑丙专, int 丛丁东丞七丞一丕丞) { }

	private bool 丈丒丙丗且专丗业丝() { }

	private void 不万且丛丕丗丐丛东(int 七丟丟业丈丘丁丐丕, int 且丛东丄世世丑丙专, int 丛丁东丞七丞一丕丞) { }

	private void 与不专三丆丏与丞丙(int 丕七东丒丟万丆丟丘, int 丛丁东丞七丞一丕丞) { }

	private void 丘上丟且丗七丐丁丞(int 丕七东丒丟万丆丟丘, int 丛丁东丞七丞一丕丞) { }

	private void 业丕丗世与世专与丞(T[] 丌丆东丒万丝业丛丘, int 丕七东丒丟万丆丟丘, int 丛丁东丞七丞一丕丞, Action<T, Boolean> 七丈丟丗丛万丈丕万) { }

	private string 丝一三丆与丕丘丂丕(int 丑上丛万丅丂上东丘, int 七且丆丟三丑丑丝下) { }

	private string 丟丒丈不丙丄丘丗丗(int 丑上丛万丅丂上东丘, int 七且丆丟三丑丑丝下) { }

	private string 丟丒丈不丙丄丘丗丗(int 丑上丛万丅丂上东丘) { }

}
