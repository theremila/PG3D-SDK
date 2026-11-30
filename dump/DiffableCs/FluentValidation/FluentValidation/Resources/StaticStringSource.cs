namespace FluentValidation.Resources;

public class StaticStringSource : IStringSource
{
	private readonly string _message; //Field offset: 0x10

	public StaticStringSource(string message) { }

	public override string GetString(ICommonContext context) { }

}
