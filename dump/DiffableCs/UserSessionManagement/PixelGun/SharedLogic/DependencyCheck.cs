namespace PixelGun.SharedLogic;

[Nullable(0)]
[NullableContext(1)]
internal sealed class DependencyCheck : IDependencyCheck
{

	public DependencyCheck() { }

	private override Type PixelGun.SharedLogic.IDependencyCheck.GetILoggerType() { }

	private override string PixelGun.SharedLogic.IDependencyCheck.TestJson(string jsonString) { }

	private override bool PixelGun.SharedLogic.IDependencyCheck.TryLog(object logger, string message, out string explanation) { }

}
