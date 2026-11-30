namespace FluentValidation.Resources;

public class LazyStringSource : IStringSource
{
	private readonly Func<ICommonContext, String> _stringProvider; //Field offset: 0x10

	public LazyStringSource(Func<ICommonContext, String> stringProvider) { }

	public override string GetString(ICommonContext context) { }

}
