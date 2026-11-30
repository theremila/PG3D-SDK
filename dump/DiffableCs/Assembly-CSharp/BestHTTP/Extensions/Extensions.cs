namespace BestHTTP.Extensions;

[Extension]
public static class Extensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Char, Boolean> <>9__21_0; //Field offset: 0x8
		public static Func<Char, Boolean> <>9__25_0; //Field offset: 0x10
		public static Func<Char, Boolean> <>9__26_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <ParseOptionalHeader>b__25_0(char ch) { }

		internal bool <ParseQualityParams>b__26_0(char ch) { }

		internal bool <ReadPossibleQuotedText>b__21_0(char ch) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		public char block; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <Read>b__0(char ch) { }

	}

	private static readonly Regex validIpV4AddressRegex; //Field offset: 0x0

	private static Extensions() { }

	[Extension]
	public static string AsciiToString(Byte[] bytes) { }

	[Extension]
	public static string CalculateMD5Hash(string input) { }

	[Extension]
	public static string CalculateMD5Hash(Byte[] input) { }

	[Extension]
	public static String[] FindOption(string str, string option) { }

	[Extension]
	public static Byte[] GetASCIIBytes(string str) { }

	[Extension]
	public static string GetRequestPathAndQueryURL(Uri uri) { }

	[Extension]
	public static bool IsHostIsAnIPAddress(Uri uri) { }

	public static bool IsIpV4AddressValid(string address) { }

	public static bool IsIpV6AddressValid(string address) { }

	[Extension]
	internal static List<HeaderValue> ParseOptionalHeader(string str) { }

	[Extension]
	internal static List<HeaderValue> ParseQualityParams(string str) { }

	[Extension]
	internal static Nullable<Char> Peek(string str, int pos) { }

	[Extension]
	internal static string Read(string str, ref int pos, Func<Char, Boolean> block, bool needResult = true) { }

	[Extension]
	internal static string Read(string str, ref int pos, char block, bool needResult = true) { }

	[Extension]
	public static void ReadBuffer(Stream stream, Byte[] buffer) { }

	[Extension]
	internal static string ReadPossibleQuotedText(string str, ref int pos) { }

	[Extension]
	public static void SendAsASCII(BinaryWriter stream, string str) { }

	[Extension]
	internal static void SkipWhiteSpace(string str, ref int pos) { }

	[Extension]
	public static DateTime ToDateTime(string str, DateTime defaultValue = null) { }

	[Extension]
	public static int ToInt32(string str, int defaultValue = 0) { }

	[Extension]
	public static long ToInt64(string str, long defaultValue = 0) { }

	[Extension]
	public static string ToStrOrEmpty(string str) { }

	[Extension]
	internal static string TrimAndLower(string str) { }

	[Extension]
	public static void WriteAll(MemoryStream ms, Byte[] buffer) { }

	[Extension]
	public static void WriteArray(Stream stream, Byte[] array) { }

	[Extension]
	public static void WriteLine(FileStream fs, string format, Object[] values) { }

	[Extension]
	public static void WriteLine(FileStream fs, string line) { }

	[Extension]
	public static void WriteLine(FileStream fs) { }

	[Extension]
	public static void WriteLine(MemoryStream ms) { }

	[Extension]
	public static void WriteLine(MemoryStream ms, string str) { }

	[Extension]
	public static void WriteString(MemoryStream ms, string str) { }

}
