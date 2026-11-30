namespace FluentValidation;

public class ValidatorConfiguration
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MessageFormatter> <>9__38_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal MessageFormatter <.ctor>b__38_0() { }

	}

	private Func<Type, MemberInfo, LambdaExpression, String> _propertyNameResolver; //Field offset: 0x10
	private Func<Type, MemberInfo, LambdaExpression, String> _displayNameResolver; //Field offset: 0x18
	private Func<MessageFormatter> _messageFormatterFactory; //Field offset: 0x20
	private Func<PropertyValidator, String> _errorCodeResolver; //Field offset: 0x28
	private ILanguageManager _languageManager; //Field offset: 0x30
	[CompilerGenerated]
	private CascadeMode <CascadeMode>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <PropertyChainSeparator>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ValidatorSelectorOptions <ValidatorSelectors>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <DisableAccessorCache>k__BackingField; //Field offset: 0x50

	public CascadeMode CascadeMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool DisableAccessorCache
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<Type, MemberInfo, LambdaExpression, String> DisplayNameResolver
	{
		 get { } //Length: 5
	}

	public Func<PropertyValidator, String> ErrorCodeResolver
	{
		 get { } //Length: 5
	}

	public ILanguageManager LanguageManager
	{
		 get { } //Length: 5
	}

	public Func<MessageFormatter> MessageFormatterFactory
	{
		 get { } //Length: 5
	}

	public string PropertyChainSeparator
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Func<Type, MemberInfo, LambdaExpression, String> PropertyNameResolver
	{
		 get { } //Length: 5
	}

	public ValidatorSelectorOptions ValidatorSelectors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ValidatorConfiguration() { }

	private static string DefaultDisplayNameResolver(Type type, MemberInfo memberInfo, LambdaExpression expression) { }

	private static string DefaultErrorCodeResolver(PropertyValidator validator) { }

	private static string DefaultPropertyNameResolver(Type type, MemberInfo memberInfo, LambdaExpression expression) { }

	[CompilerGenerated]
	public CascadeMode get_CascadeMode() { }

	[CompilerGenerated]
	public bool get_DisableAccessorCache() { }

	public Func<Type, MemberInfo, LambdaExpression, String> get_DisplayNameResolver() { }

	public Func<PropertyValidator, String> get_ErrorCodeResolver() { }

	public ILanguageManager get_LanguageManager() { }

	public Func<MessageFormatter> get_MessageFormatterFactory() { }

	[CompilerGenerated]
	public string get_PropertyChainSeparator() { }

	public Func<Type, MemberInfo, LambdaExpression, String> get_PropertyNameResolver() { }

	[CompilerGenerated]
	public ValidatorSelectorOptions get_ValidatorSelectors() { }

}
