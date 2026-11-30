namespace HuaweiMobileServices.Utils;

[Extension]
internal static class AndroidJavaObjectExtensions
{
	[CompilerGenerated]
	private sealed class <>c__18
	{
		public static readonly <>c__18<T> <>9; //Field offset: 0x0
		public static Func<T, AndroidJavaObject> <>9__18_0; //Field offset: 0x0

		private static <>c__18`1() { }

		public <>c__18`1() { }

		internal AndroidJavaObject <AsJavaSetFromWrapper>b__18_0(T javaWrapper) { }

	}

	[CompilerGenerated]
	private sealed class <>c__24
	{
		public static readonly <>c__24<T> <>9; //Field offset: 0x0
		public static Func<T, AndroidJavaObject> <>9__24_0; //Field offset: 0x0

		private static <>c__24`1() { }

		public <>c__24`1() { }

		internal AndroidJavaObject <AsJavaArrayFromWrapper>b__24_0(T element) { }

	}

	[CompilerGenerated]
	private sealed class <>c__7
	{
		public static readonly <>c__7<T> <>9; //Field offset: 0x0
		public static Func<T, AndroidJavaObject> <>9__7_0; //Field offset: 0x0

		private static <>c__7`1() { }

		public <>c__7`1() { }

		internal AndroidJavaObject <AsJavaListFromWrapper>b__7_0(T javaWrapper) { }

	}

	private static readonly AndroidJavaClass sJavaArrays; //Field offset: 0x0

	private static AndroidJavaObjectExtensions() { }

	[Extension]
	public static T[] AsArray(AndroidJavaObject javaObject) { }

	[Extension]
	public static bool AsBool(AndroidJavaObject javaBool) { }

	[Extension]
	public static Nullable<Double> AsDouble(AndroidJavaObject javaLongObject) { }

	[Extension]
	public static HMSException AsException(AndroidJavaObject javaException) { }

	[Extension]
	public static int AsInt(AndroidJavaObject javaInt) { }

	[Extension]
	public static IList<Int32> AsIntList(AndroidJavaObject javaList) { }

	[Extension]
	public static AndroidJavaObject AsJavaArray(T[] array) { }

	[Extension]
	public static AndroidJavaObject AsJavaArray(T[] array, Func<T, AndroidJavaObject> converter) { }

	[Extension]
	public static AndroidJavaObject AsJavaArrayFromWrapper(T[] array) { }

	[Extension]
	public static AndroidJavaObject AsJavaBoolean(bool value) { }

	[Extension]
	public static AndroidJavaObject AsJavaException(HMSException hMSException) { }

	[Extension]
	public static AndroidJavaObject AsJavaInteger(int value) { }

	[Extension]
	public static AndroidJavaObject AsJavaList(IList<T> list) { }

	[Extension]
	public static AndroidJavaObject AsJavaListFromWrapper(IList<T> list) { }

	[Extension]
	public static AndroidJavaObject AsJavaSet(ISet<T> set) { }

	[Extension]
	public static AndroidJavaObject AsJavaSetFromWrapper(ISet<T> set) { }

	[Extension]
	public static AndroidJavaObject AsJavaString(string value) { }

	[Extension]
	public static AndroidJavaObject AsJavaStringList(IList<String> list) { }

	[Extension]
	public static AndroidJavaObject AsJavaUri(string value) { }

	[Extension]
	public static IList<T> AsList(AndroidJavaObject javaList) { }

	[Extension]
	public static IList<T> AsListFromWrappable(AndroidJavaObject javaList) { }

	[Extension]
	public static Nullable<Int64> AsLong(AndroidJavaObject javaLongObject) { }

	[Extension]
	public static ISet<T> AsSet(AndroidJavaObject javaSet) { }

	[Extension]
	public static ISet<T> AsSetFromWrappable(AndroidJavaObject javaSet) { }

	[Extension]
	public static string AsString(AndroidJavaObject javaString) { }

	[Extension]
	public static String[] AsStringArray(AndroidJavaObject javaObject) { }

	[Extension]
	public static IList<String> AsStringList(AndroidJavaObject javaList) { }

	[Extension]
	public static ISet<String> AsStringSet(AndroidJavaObject javaSet) { }

	[Extension]
	public static T AsWrapper(AndroidJavaObject javaObject) { }

}
