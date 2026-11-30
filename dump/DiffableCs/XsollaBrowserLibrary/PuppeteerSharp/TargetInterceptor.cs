namespace PuppeteerSharp;

internal sealed class TargetInterceptor : MulticastDelegate
{

	public TargetInterceptor(object object, IntPtr method) { }

	public override void Invoke(Target createdTarget, Target parentTarget) { }

}
