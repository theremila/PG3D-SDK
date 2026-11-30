namespace Rilisoft;

internal abstract class StateMachine : VTableHolder
{
	internal abstract class 丄下一丘丈三丅丛丑
	{
		protected StateMachine<T> 丛丂丒且丗丘丕丅丙; //Field offset: 0x0
		[CompilerGenerated]
		private T <东丑丙丙专丏丕丈丂>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private T <丐业丅万且与一世一>k__BackingField; //Field offset: 0x0

		public private T 丗不丟丈东丞丂丂一
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private T 丘专丘丕下上丟丐下
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丄下一丘丈三丅丛丑(T 七丆业专丒丌丌丏丄, T 丄丗丈万丆丅丅丏不, StateMachine<T> 丁与丆丞且丄七下与) { }

		[CompilerGenerated]
		public T 丁且三丝专丐丑丟丗() { }

		public override void 丁且丏上东丝专上丗() { }

		[CompilerGenerated]
		private void 丂丈丌一丁丈三丟丒(T 丞丟丟上七丗不下丐) { }

		[CompilerGenerated]
		private void 丅七丅丕丛丄专丗丞(T 丞丟丟上七丗不下丐) { }

		[CompilerGenerated]
		public T 且丌上三一丘丑丂丑() { }

	}

	internal abstract class 丌丛丌丆丂丂丕不丁
	{
		protected StateMachine<T> 丛丂丒且丗丘丕丅丙; //Field offset: 0x0
		[CompilerGenerated]
		private T <丐丄丟丟丁与丞上不>k__BackingField; //Field offset: 0x0

		public private T 丅丏万上丂丗丛世不
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丌丛丌丆丂丂丕不丁(T 万丁上丈一世丟丗丁, StateMachine<T> 丁与丆丞且丄七下与) { }

		public override void In(T 丗业丛丂丄专丑丐与) { }

		public override void Out(T 丑下丌丑不丂丟丂七) { }

		public override void Update() { }

		[CompilerGenerated]
		private void 与丞丐世万七丄世业(T 丞丟丟上七丗不下丐) { }

		[CompilerGenerated]
		public T 专丂三世丒丗三七丟() { }

		protected void 丗不丟丈东丞丂丂一(T 丗丁丈丒丕三丗东丅) { }

	}

	[SerializeField]
	[TextArea(5, 10)]
	private string _callHistory; //Field offset: 0x0
	private List<String> 且丑丛下丅七丈丑丆; //Field offset: 0x0
	private int 丟丛丂下丂一丆丙丙; //Field offset: 0x0
	private bool 上丟丅丅且丛丏东且; //Field offset: 0x0
	private 丌丛丌丆丂丂丕不丁<T, T> 世丌丑世丁丄一丞丌; //Field offset: 0x0
	private Dictionary<T, 丌丛丌丆丂丂丕不丁<T, T>> 一下丈东且丐丏丘丒; //Field offset: 0x0
	private List<丄下一丘丈三丅丛丑<T, T>> 丝专上丝丆丈不丌丄; //Field offset: 0x0
	[CompilerGenerated]
	private 丌丛丌丆丂丂丕不丁<T, T> <丒丝丞丄上丛丏一丅>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T, T> 丙丙三三与万与丝丝; //Field offset: 0x0

	public event Action<T, T> 丙丙三三与万与丝丝
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public bool 与丘丝上丈丕丐丌且
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public private 丌丛丌丆丂丂丕不丁<T, T> 丛丅丏万丁丌世丒世
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StateMachine`1() { }

	[CompilerGenerated]
	public void add_OnStateChanged(Action<T, T> 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public 丌丛丌丆丂丂丕不丁<T, T> get_CurrentState() { }

	public bool get_Enabled() { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action<T, T> 丞丟丟上七丗不下丐) { }

	public void set_Enabled(bool 丞丟丟上七丗不下丐) { }

	public void To(T 万丁上丈一世丟丗丁) { }

	protected StateMachine<T> 丆丞丘丑丆不丂一不(丄下一丘丈三丅丛丑<T, T> 三东丆一丐一丌丄上) { }

	protected override void 万不丝业丄下下丛世() { }

	[CompilerGenerated]
	private void 丏丒丁丈万丅丙丑丄(丌丛丌丆丂丂丕不丁<T, T> 丞丟丟上七丗不下丐) { }

	protected StateMachine<T> 丗丘丌丏丛丏丌与丐(丌丛丌丆丂丂丕不丁<T, T> 丗丁丈丒丕三丗东丅) { }

	protected void 东丄丅丛三丗万丂一() { }

}
