namespace Microsoft.Extensions.Logging;

internal class LogValuesFormatter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, Object> <>9__21_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <FormatArgument>b__21_0(object o) { }

	}

	private static readonly Object[] EmptyArray; //Field offset: 0x0
	private static readonly Char[] FormatDelimiters; //Field offset: 0x8
	private readonly string _format; //Field offset: 0x10
	private readonly List<String> _valueNames; //Field offset: 0x18
	[CompilerGenerated]
	private string <OriginalFormat>k__BackingField; //Field offset: 0x20

	public private string OriginalFormat
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public List<String> ValueNames
	{
		 get { } //Length: 5
	}

	private static LogValuesFormatter() { }

	public LogValuesFormatter(string format) { }

	private static int FindBraceIndex(string format, char brace, int startIndex, int endIndex) { }

	private static int FindIndexOfAny(string format, Char[] chars, int startIndex, int endIndex) { }

	public string Format(Object[] values) { }

	private object FormatArgument(object value) { }

	[CompilerGenerated]
	public string get_OriginalFormat() { }

	public List<String> get_ValueNames() { }

	public KeyValuePair<String, Object> GetValue(Object[] values, int index) { }

	[CompilerGenerated]
	private void set_OriginalFormat(string value) { }

}
