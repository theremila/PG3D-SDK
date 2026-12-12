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

		internal void 东丒东丒不一丙不专(GameObject obj, bool active) { }

	}

	private enum 万一丟丟与且丈丝上 : int
	{
		N_LAST_BULLETS = 0,
		PERCENTAGE = 1,
	}

	[CompilerGenerated]
	private sealed class 万丑丁专丒万丌丏丒 : IEnumerator<Object>, IEnumerator, IDisposable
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
		public 万丑丁专丒万丌丏丒(int <>1__state) { }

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

	private static readonly int 丒且上丂不专与丒丏; //Field offset: 0x0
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
	private 万一丟丟与且丈丝上 bulletCalculationMethod; //Field offset: 0xA0
	[SerializeField]
	private bool isActivateOnlyCurrentObjects; //Field offset: 0xA4
	private bool 丘不丕丁丙下且丟丝; //Field offset: 0xA5
	private WeaponSounds 丒一丅一丂不丆丞上; //Field offset: 0xA8
	private readonly Dictionary<Renderer, KeyValuePair`2<Renderer, Boolean>[]> 丞丄世丈上上丏丘一; //Field offset: 0xB0
	private bool 丄丒丘丕一丏业七丛; //Field offset: 0xB8
	private bool 世上丆一与丐专丞七; //Field offset: 0xB9

	private bool 且三业与不世丟丛丂
	{
		private get { } //Length: 223
	}

	private static AmmoUpdaterWorldSpace() { }

	public AmmoUpdaterWorldSpace() { }

	private void Awake() { }

	private void Update() { }

	private void 丅丝丙七专丘东丐丕(int 丒七丘万丐丕丕业丈, int 丁丙丞专丞丙且专丐, int 七与与丌上丛三丁一) { }

	private void 丆丁丙下万丛且丟一(T[] 与万丒东东丗丕下丑, int 丕丄丏上丝丛丈且丑, int 七与与丌上丛三丁一, Action<T, Boolean> 东丐丐丗丝上丑东丁) { }

	private string 万丝专丂与业丏丛下(int 下一丒专丒丐丟专下, int 丏丌万东丕万与三一) { }

	private string 万丝专丂与业丏丛下(int 下一丒专丒丐丟专下) { }

	private void 丌丕丄下丝世丅与丄(int 丕丄丏上丝丛丈且丑, int 七与与丌上丛三丁一) { }

	private void 丐万丆世丄丙丛一丗(int 丕丄丏上丝丛丈且丑, int 七与与丌上丛三丁一) { }

	[IteratorStateMachine(typeof(万丑丁专丒万丌丏丒))]
	private IEnumerator 丒三丒一一丛丛丈七(float 丘丗丙上且三丒丏丛, int 丕丄丏上丝丛丈且丑, int 丁丙丞专丞丙且专丐, int 七与与丌上丛三丁一) { }

	private string 世丈丒丕丞丕丞丅丂(int 下一丒专丒丐丟专下, int 丏丌万东丕万与三一) { }

	private bool 业丗与丌丟一丛三不() { }

	private void 东丕丑丑世丒业丄七(Renderer 丒上丂上丏世丄丘丈, bool 丗三丛丄与丁丆丗丆) { }

}
