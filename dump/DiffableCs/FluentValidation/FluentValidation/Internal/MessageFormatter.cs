namespace FluentValidation.Internal;

public class MessageFormatter
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass16_0
	{
		public IDictionary<String, Object> values; //Field offset: 0x10

		public <>c__DisplayClass16_0() { }

		internal string <ReplacePlaceholdersWithValues>b__0(Match m) { }

	}

	private static readonly Regex _keyRegex; //Field offset: 0x0
	private readonly Dictionary<String, Object> _placeholderValues; //Field offset: 0x10
	private Object[] _additionalArguments; //Field offset: 0x18
	private bool _shouldUseAdditionalArgs; //Field offset: 0x20

	public Object[] AdditionalArguments
	{
		 get { } //Length: 5
	}

	public Dictionary<String, Object> PlaceholderValues
	{
		 get { } //Length: 5
	}

	private static MessageFormatter() { }

	public MessageFormatter() { }

	public MessageFormatter AppendArgument(string name, object value) { }

	public MessageFormatter AppendPropertyName(string name) { }

	public MessageFormatter AppendPropertyValue(object value) { }

	public override string BuildMessage(string messageTemplate) { }

	public Object[] get_AdditionalArguments() { }

	public Dictionary<String, Object> get_PlaceholderValues() { }

	protected override string ReplacePlaceholdersWithValues(string template, IDictionary<String, Object> values) { }

}
