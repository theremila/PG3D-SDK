namespace ExitGames.Client.Photon;

public class SupportClass
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__18_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public int millisecondsInterval; //Field offset: 0x10
		public Func<Boolean> myThread; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal void <StartBackgroundCalls>b__0() { }

	}

	internal sealed class IntegerMillisecondsDelegate : MulticastDelegate
	{

		public IntegerMillisecondsDelegate(object object, IntPtr method) { }

		public override int Invoke() { }

	}

	internal class ThreadSafeRandom
	{
		private static readonly Random _r; //Field offset: 0x0

		private static ThreadSafeRandom() { }

		public static int Next() { }

	}

	private static List<Thread> threadList; //Field offset: 0x0
	protected private static IntegerMillisecondsDelegate IntegerMilliseconds; //Field offset: 0x8

	private static SupportClass() { }

	public static string ByteArrayToString(Byte[] list) { }

	public static uint CalculateCrc(Byte[] buffer, int length) { }

	[Obsolete("Use StartBackgroundCalls() instead. It works with StopBackgroundCalls().")]
	public static byte CallInBackground(Func<Boolean> myThread, int millisecondsInterval = 100, string taskName = "") { }

	public static string DictionaryToString(IDictionary dictionary) { }

	public static string DictionaryToString(IDictionary dictionary, bool includeTypes) { }

	public static List<MethodInfo> GetMethods(Type type, Type attribute) { }

	public static int GetTickCount() { }

	public static byte StartBackgroundCalls(Func<Boolean> myThread, int millisecondsInterval = 100, string taskName = "") { }

	public static void WriteStackTrace(Exception throwable, TextWriter stream) { }

	public static void WriteStackTrace(Exception throwable) { }

}
