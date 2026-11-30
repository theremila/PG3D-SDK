namespace FluentValidation.Resources;

public interface ILanguageManager
{

	public string GetString(string key, CultureInfo culture = null) { }

}
