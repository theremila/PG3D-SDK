namespace PixelGun.SharedLogic;

[NullableContext(1)]
internal interface IIntegrationCheck
{

	internal string Environment
	{
		internal get { } //Length: 0
	}

	internal Version Version
	{
		internal get { } //Length: 0
	}

	internal void CheckLogging(string message) { }

	internal string get_Environment() { }

	internal Version get_Version() { }

	internal void SetLogger(ILogger logger) { }

}
