namespace CubicId.Sdk.SecureStorage;

internal sealed class EncryptedPlayerPrefs
{
	private readonly UTF8Encoding _defaultEncoding; //Field offset: 0x10
	private readonly AesFacade _aesFacade; //Field offset: 0x18

	public EncryptedPlayerPrefs(Byte[] masterKey) { }

	public void DeleteKey(string key) { }

	public string GetString(string key, string defaultValue = "") { }

	public bool HasKey(string key) { }

	public void Save() { }

	public void SetString(string key, string value) { }

	[CanBeNull]
	private string WrapString(string s) { }

}
