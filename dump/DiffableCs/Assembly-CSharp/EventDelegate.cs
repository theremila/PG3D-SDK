//Type is in global namespace

public class EventDelegate
{
	internal class Parameter
	{
		public object obj; //Field offset: 0x10
		public string field; //Field offset: 0x18
		private object mValue; //Field offset: 0x20
		public Type expectedType; //Field offset: 0x28
		public bool cached; //Field offset: 0x30
		public PropertyInfo propInfo; //Field offset: 0x38
		public FieldInfo fieldInfo; //Field offset: 0x40

		public Type type
		{
			 get { } //Length: 172
		}

		public object value
		{
			 get { } //Length: 611
			 set { } //Length: 13
		}

		public Parameter() { }

		public Parameter(object 且丄丐丄丒丌东丙万, string 上专丕不丅丈丈东丑) { }

		public Parameter(object 世丑业丄东丁世丙丕) { }

		public Type get_type() { }

		public object get_value() { }

		public void set_value(object 丞丟丟上七丗不下丐) { }

	}

	internal sealed class 丌丈丙丕与丐东业丝 : MulticastDelegate
	{

		public 丌丈丙丕与丐东业丝(object 业丌丑业下丑丄丑丛, IntPtr 东专丝丛下下专丁丗) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 丑一丁丒丈丂丕丛丘, object 业丌丑业下丑丄丑丛) { }

		public override void EndInvoke(IAsyncResult 丐丈丗丗丟丟三丅丌) { }

		public override void Invoke() { }

	}

	private static int s_Hash; //Field offset: 0x0
	[SerializeField]
	private MonoBehaviour mTarget; //Field offset: 0x10
	[SerializeField]
	private string mMethodName; //Field offset: 0x18
	[SerializeField]
	private Parameter[] mParameters; //Field offset: 0x20
	public bool oneShot; //Field offset: 0x28
	private 丌丈丙丕与丐东业丝 mCachedCallback; //Field offset: 0x30
	private bool mRawDelegate; //Field offset: 0x38
	private bool mCached; //Field offset: 0x39
	private MethodInfo mMethod; //Field offset: 0x40
	private ParameterInfo[] mParameterInfos; //Field offset: 0x48
	private Object[] mArgs; //Field offset: 0x50

	public bool isEnabled
	{
		 get { } //Length: 201
	}

	public bool isValid
	{
		 get { } //Length: 151
	}

	public string methodName
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public Parameter[] parameters
	{
		 get { } //Length: 42
	}

	public MonoBehaviour target
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	private static EventDelegate() { }

	public EventDelegate(MonoBehaviour 下丑丞丛丛丏世丐丆, string 丒丌不一万丒丛丈丈) { }

	public EventDelegate() { }

	public EventDelegate(丌丈丙丕与丐东业丝 丅业丈丄丟丏业丞丐) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public bool get_isEnabled() { }

	public bool get_isValid() { }

	public string get_methodName() { }

	public Parameter[] get_parameters() { }

	public MonoBehaviour get_target() { }

	public virtual int GetHashCode() { }

	public static bool Remove(List<EventDelegate> 且不世丌丄丘丁丄丈, 丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘) { }

	public static bool Remove(List<EventDelegate> 且不世丌丄丘丁丄丈, EventDelegate 丑三丗丝业专丟丌丏) { }

	public void set_methodName(string 丞丟丟上七丗不下丐) { }

	public void set_target(MonoBehaviour 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	private static bool 丂丗七一丆下丙丒且(丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘) { }

	public static bool 丂丗七一丆下丙丒且(List<EventDelegate> 且不世丌丄丘丁丄丈) { }

	public static void 丆丒万三专不丞丟万(List<EventDelegate> 且不世丌丄丘丁丄丈) { }

	public bool 丆丒万三专不丞丟万() { }

	private static string 万专丌丌一丐丘丛专(丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘) { }

	public static EventDelegate 不丆与丅丟丑七下丝(List<EventDelegate> 且不世丌丄丘丁丄丈, 丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘) { }

	public static void 不丆与丅丟丑七下丝(List<EventDelegate> 且不世丌丄丘丁丄丈, EventDelegate 与丁丄专丑万一丂世) { }

	private void 不丆与丅丟丑七下丝(丌丈丙丕与丐东业丝 丅业丈丄丟丏业丞丐) { }

	public void 不丆与丅丟丑七下丝(MonoBehaviour 下丑丞丛丛丏世丐丆, string 丒丌不一万丒丛丈丈) { }

	public void 专丛与丝七东丛不一() { }

	public static EventDelegate 丕东丞三丗丄丌丅专(List<EventDelegate> 且不世丌丄丘丁丄丈, 丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘) { }

	public static EventDelegate 丕东丞三丗丄丌丅专(List<EventDelegate> 且不世丌丄丘丁丄丈, 丌丈丙丕与丐东业丝 丑一丁丒丈丂丕丛丘, bool 不专上丛且丞丕丁丞) { }

	public static void 丕东丞三丗丄丌丅专(List<EventDelegate> 且不世丌丄丘丁丄丈, EventDelegate 丑三丗丝业专丟丌丏) { }

	public static void 丕东丞三丗丄丌丅专(List<EventDelegate> 且不世丌丄丘丁丄丈, EventDelegate 丑三丗丝业专丟丌丏, bool 不专上丛且丞丕丁丞) { }

	private void 丟丟一一东东丟丘丏() { }

}
