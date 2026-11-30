namespace System.Threading;

[ComVisible(True)]
public sealed class Mutex : WaitHandle
{

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	public Mutex(bool initiallyOwned) { }

	private static IntPtr CreateMutex_icall(bool initiallyOwned, Char* name, int name_length, out bool created) { }

	private static IntPtr CreateMutex_internal(bool initiallyOwned, string name, out bool created) { }

	[ReliabilityContract(Consistency::WillNotCorruptState (3), Cer::MayFail (1))]
	public void ReleaseMutex() { }

	private static bool ReleaseMutex_internal(IntPtr handle) { }

}
