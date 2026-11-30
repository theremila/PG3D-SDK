namespace Cysharp.Threading.Tasks;

public struct SwitchToMainThreadAwaitable
{
	internal struct Awaiter : ICriticalNotifyCompletion
	{
		private readonly PlayerLoopTiming playerLoopTiming; //Field offset: 0x0
		private readonly CancellationToken cancellationToken; //Field offset: 0x8

		public bool IsCompleted
		{
			 get { } //Length: 166
		}

		public Awaiter(PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken) { }

		public bool get_IsCompleted() { }

		public void GetResult() { }

		public override void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly PlayerLoopTiming playerLoopTiming; //Field offset: 0x0
	private readonly CancellationToken cancellationToken; //Field offset: 0x8

	public SwitchToMainThreadAwaitable(PlayerLoopTiming playerLoopTiming, CancellationToken cancellationToken) { }

	public Awaiter GetAwaiter() { }

}
