namespace PuppeteerSharp.Helpers;

internal class RemoteObjectHelper
{
	[CompilerGenerated]
	private struct <ReleaseObjectAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public RemoteObject remoteObject; //Field offset: 0x20
		public CDPSession client; //Field offset: 0x28
		public ILogger logger; //Field offset: 0x30
		private ConfiguredTaskAwaiter<JObject> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	[AsyncStateMachine(typeof(<ReleaseObjectAsync>d__1))]
	internal static Task ReleaseObjectAsync(CDPSession client, RemoteObject remoteObject, ILogger logger) { }

	internal static object ValueFromRemoteObject(RemoteObject remoteObject, bool stringify = false) { }

	private static object ValueFromType(JToken value, RemoteObjectType objectType, bool stringify = false) { }

	private static object ValueFromUnserializableValue(RemoteObject remoteObject, string unserializableValue) { }

}
