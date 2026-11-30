namespace PixelGun.SharedLogic;

internal interface IDependencyCheck
{

	internal Type GetILoggerType() { }

	internal string TestJson(string jsonString) { }

	internal bool TryLog(object logger, string message, out string explanation) { }

}
