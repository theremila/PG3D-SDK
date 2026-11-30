namespace Firebase.AppCheck;

internal class AppCheckInternal : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	internal AppCheckInternal(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public Task<AppCheckTokenInternal> GetAppCheckTokenAsync(bool forceRefresh) { }

	internal static HandleRef getCPtr(AppCheckInternal obj) { }

	internal static AppCheckInternal GetInstance(FirebaseApp app) { }

	public void SetTokenAutoRefreshEnabled(bool isTokenAutoRefreshEnabled) { }

}
