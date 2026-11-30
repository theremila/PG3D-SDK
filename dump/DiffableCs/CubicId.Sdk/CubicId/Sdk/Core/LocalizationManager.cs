namespace CubicId.Sdk.Core;

public class LocalizationManager
{
	private readonly string _tableCollectionName; //Field offset: 0x10
	private readonly CubicIdPackage _cubicIdPackage; //Field offset: 0x18

	public LocalizationManager(string tableCollectionName, CubicIdPackage cubicIdPackage) { }

	public string GetKeyAsString(long keyId) { }

	public string GetLocalizedString(string entryKey) { }

	public bool HasKey(string key) { }

	public void SetLocale(string localeCode) { }

}
