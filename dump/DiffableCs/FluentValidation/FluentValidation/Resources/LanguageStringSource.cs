namespace FluentValidation.Resources;

public class LanguageStringSource : IStringSource
{
	private readonly string _key; //Field offset: 0x10
	[CompilerGenerated]
	private Func<ICommonContext, String> <ErrorCodeFunc>k__BackingField; //Field offset: 0x18

	internal Func<ICommonContext, String> ErrorCodeFunc
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public LanguageStringSource(string key) { }

	[CompilerGenerated]
	internal Func<ICommonContext, String> get_ErrorCodeFunc() { }

	public override string GetString(ICommonContext context) { }

	[CompilerGenerated]
	internal void set_ErrorCodeFunc(Func<ICommonContext, String> value) { }

}
