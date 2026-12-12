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

		public Parameter(object 丕世上丌丆丌丑丆且, string 丞丁丑丁万丆业丏丆) { }

		public Parameter(object 丟不丏丐三丈丏不业) { }

		public Type get_type() { }

		public object get_value() { }

		public void set_value(object 丞丟丙丅下万丒丙七) { }

	}

	internal sealed class 且丂与三七丕丗丟丘 : MulticastDelegate
	{

		public 且丂与三七丕丗丟丘(object 万东丕丁不丆丟丌一, IntPtr 丆不丕丝丆丏丄上丟) { }

		public override IAsyncResult BeginInvoke(AsyncCallback 东七下丆且丗东丏丞, object 万东丕丁不丆丟丌一) { }

		public override void EndInvoke(IAsyncResult 丛丁丐丈不下丑丈丈) { }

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
	private 且丂与三七丕丗丟丘 mCachedCallback; //Field offset: 0x30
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

	public EventDelegate(MonoBehaviour 上世业且丁丝且丆丘, string 丏丑与东丁丘万三不) { }

	public EventDelegate() { }

	public EventDelegate(且丂与三七丕丗丟丘 丒专下七丝丁丅丕丂) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public bool get_isEnabled() { }

	public bool get_isValid() { }

	public string get_methodName() { }

	public Parameter[] get_parameters() { }

	public MonoBehaviour get_target() { }

	public virtual int GetHashCode() { }

	public static bool Remove(List<EventDelegate> 丞世丟丐丄丆一不丞, 且丂与三七丕丗丟丘 东七下丆且丗东丏丞) { }

	public static bool Remove(List<EventDelegate> 丞世丟丐丄丆一不丞, EventDelegate 丈丟丏丛世丅丕东专) { }

	public void set_methodName(string 丞丟丙丅下万丒丙七) { }

	public void set_target(MonoBehaviour 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	private void 七丝下丏丂丆丛东丄() { }

	private static bool 丆丒且丛丐一且丛上(且丂与三七丕丗丟丘 东七下丆且丗东丏丞) { }

	public static bool 丆丒且丛丐一且丛上(List<EventDelegate> 丞世丟丐丄丆一不丞) { }

	public static void 丈不丁丘丕丐丈世下(List<EventDelegate> 丞世丟丐丄丆一不丞) { }

	public bool 丈不丁丘丕丐丈世下() { }

	public static void 丈不万丟东专丟业丒(List<EventDelegate> 丞世丟丐丄丆一不丞, EventDelegate 上丞丅丐丒丈丆且丒) { }

	public void 丈不万丟东专丟业丒(MonoBehaviour 上世业且丁丝且丆丘, string 丏丑与东丁丘万三不) { }

	private void 丈不万丟东专丟业丒(且丂与三七丕丗丟丘 丒专下七丝丁丅丕丂) { }

	public static EventDelegate 丈不万丟东专丟业丒(List<EventDelegate> 丞世丟丐丄丆一不丞, 且丂与三七丕丗丟丘 东七下丆且丗东丏丞) { }

	private static string 专丕丐丒且世丑丑丄(且丂与三七丕丗丟丘 东七下丆且丗东丏丞) { }

	public void 专丞丁东与专不丄丏() { }

	public static EventDelegate 世丈丟万丗丂丁世丒(List<EventDelegate> 丞世丟丐丄丆一不丞, 且丂与三七丕丗丟丘 东七下丆且丗东丏丞) { }

	public static EventDelegate 世丈丟万丗丂丁世丒(List<EventDelegate> 丞世丟丐丄丆一不丞, 且丂与三七丕丗丟丘 东七下丆且丗东丏丞, bool 七丆下七丂丁丐丆丂) { }

	public static void 世丈丟万丗丂丁世丒(List<EventDelegate> 丞世丟丐丄丆一不丞, EventDelegate 丈丟丏丛世丅丕东专) { }

	public static void 世丈丟万丗丂丁世丒(List<EventDelegate> 丞世丟丐丄丆一不丞, EventDelegate 丈丟丏丛世丅丕东专, bool 七丆下七丂丁丐丆丂) { }

}
