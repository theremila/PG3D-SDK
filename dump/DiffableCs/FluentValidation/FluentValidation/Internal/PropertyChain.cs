namespace FluentValidation.Internal;

public class PropertyChain
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Expression, MemberExpression> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal MemberExpression <FromExpression>b__4_0(Expression toUnwrap) { }

	}

	private readonly List<String> _memberNames; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 60
	}

	public PropertyChain() { }

	public PropertyChain(PropertyChain parent) { }

	public PropertyChain(IEnumerable<String> memberNames) { }

	public void Add(string propertyName) { }

	public void AddIndexer(object indexer, bool surroundWithBrackets = true) { }

	public string BuildPropertyName(string propertyName) { }

	public static PropertyChain FromExpression(LambdaExpression expression) { }

	public int get_Count() { }

	public virtual string ToString() { }

}
