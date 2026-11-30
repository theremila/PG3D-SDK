namespace FluentValidation.Resources;

public class LanguageManager : ILanguageManager
{
	private readonly ConcurrentDictionary<String, Language> _languages; //Field offset: 0x10
	private readonly Language _fallback; //Field offset: 0x18
	[CompilerGenerated]
	private bool <Enabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private CultureInfo <Culture>k__BackingField; //Field offset: 0x28

	public override CultureInfo Culture
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool Enabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LanguageManager() { }

	private static Language CreateLanguage(string culture) { }

	[CompilerGenerated]
	public override CultureInfo get_Culture() { }

	[CompilerGenerated]
	public override bool get_Enabled() { }

	private Language GetCachedLanguage(CultureInfo culture) { }

	public override string GetString(string key, CultureInfo culture = null) { }

}
