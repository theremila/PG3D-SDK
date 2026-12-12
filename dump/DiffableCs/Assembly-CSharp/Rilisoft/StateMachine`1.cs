namespace Rilisoft;

internal abstract class StateMachine : VTableHolder
{
	internal abstract class 丆三丈一丅专与丗且
	{
		protected StateMachine<T> 丁丞丐且业丗丈丂丞; //Field offset: 0x0
		[CompilerGenerated]
		private T <七东不与丝丑万世万>k__BackingField; //Field offset: 0x0

		public private T 丞丘三一丈丘丐丕业
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丆三丈一丅专与丗且(T 不三丕业丆丕丙丂丐, StateMachine<T> 丁丝七丟丅丑丁丛丌) { }

		public override void In(T 世三万一丄丝丝丛下) { }

		public override void Out(T 丅丈丝丕丌丆丌丌丏) { }

		public override void Update() { }

		[CompilerGenerated]
		private void 三丆丗丘丞下丝丝丐(T 丞丟丙丅下万丒丙七) { }

		[CompilerGenerated]
		public T 丐丈丘丏丙丒与丈东() { }

		protected void 丒丌丅三专丒世不下(T 丒丕三丗七且丑丄且) { }

	}

	internal abstract class 丐七丅且丒丟丟丌丘
	{
		protected StateMachine<T> 丁丞丐且业丗丈丂丞; //Field offset: 0x0
		[CompilerGenerated]
		private T <下丙丁东丌与丑不七>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private T <丒下丐丐七东上丘丂>k__BackingField; //Field offset: 0x0

		public private T 一三一丅不东一丗七
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public private T 丒丌丅三专丒世不下
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public 丐七丅且丒丟丟丌丘(T 且丆丑不丄且丂东与, T 丌丆丆丘丞丁一丘且, StateMachine<T> 丁丝七丟丅丑丁丛丌) { }

		public override void 丅丟业丌三不丕丒不() { }

		[CompilerGenerated]
		private void 丏丕丏三丌下世丗丒(T 丞丟丙丅下万丒丙七) { }

		[CompilerGenerated]
		public T 丐丅丏一丁丌且丆世() { }

		[CompilerGenerated]
		public T 丘丂专丕丌丐丑上世() { }

		[CompilerGenerated]
		private void 丞丆与七丟丄且且丙(T 丞丟丙丅下万丒丙七) { }

	}

	[SerializeField]
	[TextArea(5, 10)]
	private string _callHistory; //Field offset: 0x0
	private List<String> 丛下且丗丑丒一丕下; //Field offset: 0x0
	private int 丐丘七业世万一丒丝; //Field offset: 0x0
	private bool 丛万丂丅七万丞丄上; //Field offset: 0x0
	private 丆三丈一丅专与丗且<T, T> 下丘丝一丄丒丈上丙; //Field offset: 0x0
	private Dictionary<T, 丆三丈一丅专与丗且<T, T>> 丘丁丞不上丆七丂专; //Field offset: 0x0
	private List<丐七丅且丒丟丟丌丘<T, T>> 万东丘丞七东丐丁一; //Field offset: 0x0
	[CompilerGenerated]
	private 丆三丈一丅专与丗且<T, T> <丄专东丗与业专丛丙>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T, T> 东三丛一不丘三丈丞; //Field offset: 0x0

	public event Action<T, T> 东三丛一不丘三丈丞
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public bool 丌丏不上丐世丅丏丝
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public private 丆三丈一丅专与丗且<T, T> 丏丈世丟丑丑丟丅上
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public StateMachine`1() { }

	[CompilerGenerated]
	public void add_OnStateChanged(Action<T, T> 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	public 丆三丈一丅专与丗且<T, T> get_CurrentState() { }

	public bool get_Enabled() { }

	[CompilerGenerated]
	public void remove_OnStateChanged(Action<T, T> 丞丟丙丅下万丒丙七) { }

	public void set_Enabled(bool 丞丟丙丅下万丒丙七) { }

	public void To(T 不三丕业丆丕丙丂丐) { }

	[CompilerGenerated]
	private void 丆七丒且丗不上丞万(丆三丈一丅专与丗且<T, T> 丞丟丙丅下万丒丙七) { }

	protected override void 下丁丕丞不丟东不丏() { }

	protected StateMachine<T> 丌丗丂丗丝丞丄与且(丐七丅且丒丟丟丌丘<T, T> 三丕东丟丒丂丗丂万) { }

	protected StateMachine<T> 丗丑丞下上丆且丂三(丆三丈一丅专与丗且<T, T> 丒丕三丗七且丑丄且) { }

	protected void 且丛丕且丛业丘且世() { }

}
