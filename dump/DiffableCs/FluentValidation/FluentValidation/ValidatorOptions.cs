namespace FluentValidation;

public static class ValidatorOptions
{
	[CompilerGenerated]
	private static readonly ValidatorConfiguration <Global>k__BackingField; //Field offset: 0x0

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.CascadeMode instead.")]
	public static CascadeMode CascadeMode
	{
		 get { } //Length: 137
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.DisableAccessorCache instead.")]
	public static bool DisableAccessorCache
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.DisplayNameResolver instead.")]
	public static Func<Type, MemberInfo, LambdaExpression, String> DisplayNameResolver
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.ErrorCodeResolver instead.")]
	public static Func<PropertyValidator, String> ErrorCodeResolver
	{
		 get { } //Length: 138
	}

	public static ValidatorConfiguration Global
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.LanguageManager instead.")]
	public static ILanguageManager LanguageManager
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.MessageFormatterFactory instead.")]
	public static Func<MessageFormatter> MessageFormatterFactory
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.PropertyChainSeparator instead.")]
	public static string PropertyChainSeparator
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.PropertyNameResolver instead.")]
	public static Func<Type, MemberInfo, LambdaExpression, String> PropertyNameResolver
	{
		 get { } //Length: 138
	}

	[Obsolete("This property will be removed in FluentValidation 10. Use ValidatorOptions.Global.ValidatorSelectors instead.")]
	public static ValidatorSelectorOptions ValidatorSelectors
	{
		 get { } //Length: 138
	}

	private static ValidatorOptions() { }

	public static CascadeMode get_CascadeMode() { }

	public static bool get_DisableAccessorCache() { }

	public static Func<Type, MemberInfo, LambdaExpression, String> get_DisplayNameResolver() { }

	public static Func<PropertyValidator, String> get_ErrorCodeResolver() { }

	[CompilerGenerated]
	public static ValidatorConfiguration get_Global() { }

	public static ILanguageManager get_LanguageManager() { }

	public static Func<MessageFormatter> get_MessageFormatterFactory() { }

	public static string get_PropertyChainSeparator() { }

	public static Func<Type, MemberInfo, LambdaExpression, String> get_PropertyNameResolver() { }

	public static ValidatorSelectorOptions get_ValidatorSelectors() { }

}
