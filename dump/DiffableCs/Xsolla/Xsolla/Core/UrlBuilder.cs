namespace Xsolla.Core;

internal class UrlBuilder
{
	private readonly StringBuilder builder; //Field offset: 0x10
	private bool isFirstParamPassed; //Field offset: 0x18

	private string Separator
	{
		private get { } //Length: 85
	}

	public UrlBuilder(string url) { }

	public UrlBuilder AddAdditionalFields(string value) { }

	public UrlBuilder AddArray(string name, T[] values) { }

	public UrlBuilder AddClientId(int value) { }

	public UrlBuilder AddCountry(string value) { }

	public UrlBuilder AddCurrency(string value) { }

	public UrlBuilder AddLimit(Nullable<Int32> value) { }

	public UrlBuilder AddLocale(string value) { }

	public UrlBuilder AddOffset(Nullable<Int32> value) { }

	public UrlBuilder AddParam(string name, string value) { }

	public UrlBuilder AddParam(string name, int value) { }

	private UrlBuilder AddParamAsArray(string name, string value) { }

	public UrlBuilder AddPlatform(string value) { }

	public UrlBuilder AddProjectId(string value) { }

	public UrlBuilder AddRedirectUri(string value) { }

	public UrlBuilder AddResponseType(string value) { }

	public UrlBuilder AddScope(string value) { }

	public UrlBuilder AddState(string value) { }

	public string Build() { }

	private string get_Separator() { }

}
