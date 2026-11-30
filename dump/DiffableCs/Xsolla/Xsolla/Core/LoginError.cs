namespace Xsolla.Core;

internal class LoginError
{
	internal class Data
	{
		public string code; //Field offset: 0x10
		public string description; //Field offset: 0x18

		public Data() { }

	}

	public Data error; //Field offset: 0x10

	public LoginError() { }

	public Error ToError() { }

}
