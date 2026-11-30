namespace GoogleMobileAds.Common;

public abstract class RcsClient : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <PostRequest>c__Iterator0 : IEnumerator, IDisposable, IEnumerator<Object>
	{
		internal UnityWebRequest <uwr>__0; //Field offset: 0x0
		internal string url; //Field offset: 0x0
		internal string jspbPayload; //Field offset: 0x0
		internal Byte[] <bodyRaw>__1; //Field offset: 0x0
		internal object $current; //Field offset: 0x0
		internal bool $disposing; //Field offset: 0x0
		internal int $PC; //Field offset: 0x0

		private override object System.Collections.Generic.IEnumerator<object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <PostRequest>c__Iterator0() { }

		private void <>__Finally0() { }

		[DebuggerHidden]
		public override void Dispose() { }

		public override bool MoveNext() { }

		[DebuggerHidden]
		public override void Reset() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	private class BypassCertificateHandler : CertificateHandler
	{

		public BypassCertificateHandler() { }

		protected virtual bool ValidateCertificate(Byte[] certificateData) { }

	}

	private const string ProdRcsUrl; //Field offset: 0x0
	internal static readonly Queue<TReport> _queue; //Field offset: 0x0
	private static readonly object _queueLock; //Field offset: 0x0
	private float _timeOfNextBatch; //Field offset: 0x0

	protected override int CountThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	protected override float TimeThresholdInSeconds
	{
		[CompilerGenerated]
		 get { } //Length: 9
	}

	private static RcsClient`1() { }

	protected RcsClient`1() { }

	protected void Enqueue(TReport item) { }

	[CompilerGenerated]
	protected override int get_CountThreshold() { }

	[CompilerGenerated]
	protected override float get_TimeThresholdInSeconds() { }

	protected string GetEpochMillis() { }

	private void OnApplicationQuit() { }

	[DebuggerHidden]
	private IEnumerator PostRequest(string url, string jspbPayload) { }

	internal void ProcessAndSendBatch() { }

	private void ResetBatchTimer() { }

	protected abstract void SendBatch(List<TReport> batch) { }

	protected void SendToRcs(string jspbPayload) { }

	private void Start() { }

	private void Update() { }

}
