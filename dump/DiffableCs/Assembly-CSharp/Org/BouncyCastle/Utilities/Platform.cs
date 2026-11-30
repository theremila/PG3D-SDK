namespace Org.BouncyCastle.Utilities;

internal abstract class Platform
{
	private static readonly CompareInfo InvariantCompareInfo; //Field offset: 0x0
	internal static readonly string NewLine; //Field offset: 0x8

	private static Platform() { }

	protected Platform() { }

	internal static IList CreateArrayList() { }

	internal static IList CreateArrayList(int capacity) { }

	internal static IList CreateArrayList(ICollection collection) { }

	internal static IList CreateArrayList(IEnumerable collection) { }

	internal static IDictionary CreateHashtable(int capacity) { }

	internal static IDictionary CreateHashtable() { }

	internal static IDictionary CreateHashtable(IDictionary dictionary) { }

	internal static Exception CreateNotImplementedException(string message) { }

	internal static void Dispose(Stream s) { }

	internal static void Dispose(TextWriter t) { }

	internal static bool EndsWith(string source, string suffix) { }

	internal static bool EqualsIgnoreCase(string a, string b) { }

	internal static string GetEnvironmentVariable(string variable) { }

	private static string GetNewLine() { }

	internal static string GetTypeName(object obj) { }

	internal static int IndexOf(string source, string value) { }

	internal static int LastIndexOf(string source, string value) { }

	internal static bool StartsWith(string source, string prefix) { }

	internal static string ToLowerInvariant(string s) { }

	internal static string ToUpperInvariant(string s) { }

}
