namespace BestHTTP.Caching;

internal sealed class HTTPCacheFileLock
{
	private static Dictionary<Uri, Object> FileLocks; //Field offset: 0x0
	private static object SyncRoot; //Field offset: 0x8

	private static HTTPCacheFileLock() { }

	public HTTPCacheFileLock() { }

	internal static object Acquire(Uri uri) { }

	internal static void Clear() { }

	internal static void Remove(Uri uri) { }

}
