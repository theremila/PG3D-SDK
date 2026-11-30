namespace System.Threading;

[ComVisible(True)]
public abstract class WaitHandle : MarshalByRefObject, IDisposable
{
	public const int WaitTimeout; //Field offset: 0x0
	private const int MAX_WAITHANDLES; //Field offset: 0x0
	private const int WAIT_OBJECT_0; //Field offset: 0x0
	private const int WAIT_ABANDONED; //Field offset: 0x0
	private const int WAIT_FAILED; //Field offset: 0x0
	private const int ERROR_TOO_MANY_POSTS; //Field offset: 0x0
	private const int ERROR_NOT_OWNED_BY_CALLER; //Field offset: 0x0
	protected static readonly IntPtr InvalidHandle; //Field offset: 0x0
	internal const int MaxWaitHandles; //Field offset: 0x0
	private IntPtr waitHandle; //Field offset: 0x18
	internal SafeWaitHandle safeWaitHandle; //Field offset: 0x20
	internal bool hasThreadAffinity; //Field offset: 0x28

	[Obsolete("Use the SafeWaitHandle property instead.")]
	public override IntPtr Handle
	{
		 get { } //Length: 140
		 set { } //Length: 241
	}

	public SafeWaitHandle SafeWaitHandle
	{
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
		 get { } //Length: 193
		[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
		 set { } //Length: 120
	}

	private static WaitHandle() { }

	protected WaitHandle() { }

	public override void Close() { }

	public override void Dispose() { }

	protected override void Dispose(bool explicitDisposing) { }

	public override IntPtr get_Handle() { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	public SafeWaitHandle get_SafeWaitHandle() { }

	private void Init() { }

	internal static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

	public override void set_Handle(IntPtr value) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::Success (2))]
	public void set_SafeWaitHandle(SafeWaitHandle value) { }

	internal void SetHandleInternal(SafeWaitHandle handle) { }

	private static void ThrowAbandonedMutexException() { }

	private static void ThrowAbandonedMutexException(int location, WaitHandle handle) { }

	internal static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	public static int WaitAny(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	public static int WaitAny(WaitHandle[] waitHandles, TimeSpan timeout, bool exitContext) { }

	private static int WaitMultiple(WaitHandle[] waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll) { }

	public override bool WaitOne() { }

	public override bool WaitOne(int millisecondsTimeout) { }

	public override bool WaitOne(TimeSpan timeout) { }

	public override bool WaitOne(int millisecondsTimeout, bool exitContext) { }

	public override bool WaitOne(TimeSpan timeout, bool exitContext) { }

	private bool WaitOne(long timeout, bool exitContext) { }

	private static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext) { }

}
