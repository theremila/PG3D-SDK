namespace FluentValidation.Resources;

public abstract class Language
{
	private readonly Dictionary<String, String> _translations; //Field offset: 0x10

	protected Language() { }

	public override string GetTranslation(string key) { }

	public override void Translate(string key, string message) { }

	public void Translate(string message) { }

}
