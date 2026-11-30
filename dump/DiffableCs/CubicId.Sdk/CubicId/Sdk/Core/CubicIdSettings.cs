namespace CubicId.Sdk.Core;

[CreateAssetMenu(fileName = "CubicIdSettings", menuName = "CubicId/CubicIdSettings", order = 1)]
public sealed class CubicIdSettings : ScriptableObject
{
	public List<LinkSetting> Links; //Field offset: 0x18
	public LocaleStyle LocaleStyle; //Field offset: 0x20
	public string ProjectName; //Field offset: 0x28
	public List<CubicIdConsentKind> SupportedConsents; //Field offset: 0x30
	public string ConsentTextVersion; //Field offset: 0x38

	[CanBeNull]
	internal string SentConsentTextVersion
	{
		internal get { } //Length: 42
	}

	public CubicIdSettings() { }

	[CanBeNull]
	public string FindUrl(string linkID) { }

	internal string get_SentConsentTextVersion() { }

	internal bool SupportsConsent(CubicIdConsentKind kind) { }

}
