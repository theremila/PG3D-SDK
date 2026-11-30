namespace HuaweiMobileServices.CloudStorage;

public class StorageException : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0
	public static readonly int ERROR_UNKNOWN; //Field offset: 0x8
	public static readonly int ERROR_PROJECT_NOT_FOUND; //Field offset: 0xC
	public static readonly int ERROR_BUCKET_NOT_FOUND; //Field offset: 0x10
	public static readonly int ERROR_OBJECT_NOT_FOUND; //Field offset: 0x14
	public static readonly int ERROR_QUOTA_EXCEEDED; //Field offset: 0x18
	public static readonly int ERROR_NOT_AUTHENTICATED; //Field offset: 0x1C
	public static readonly int ERROR_NOT_PERMISSION; //Field offset: 0x20
	public static readonly int ERROR_OPERATION_FREQUENT; //Field offset: 0x24
	public static readonly int ERROR_INVALID_HASH_VERIFY; //Field offset: 0x28
	public static readonly int ERROR_CANCELED; //Field offset: 0x2C
	public static readonly int ERROR_REQUEST_TIMEOUT; //Field offset: 0x30
	public static readonly int ERROR_FILE_ACCESS; //Field offset: 0x34
	public static readonly int ERROR_SERVER_RSP_INVALID; //Field offset: 0x38
	public static readonly int ERROR_META_SHA_EMPTY; //Field offset: 0x3C
	public static readonly int ERROR_NETWORK_UNAVAILABLE; //Field offset: 0x40
	public static readonly int ERROR_RANGE_UNSATISFIABLE; //Field offset: 0x44
	public static readonly int ERROR_REQUEST_DENIED; //Field offset: 0x48
	public static readonly int ERROR_PARAM_INVALID; //Field offset: 0x4C

	public AndroidJavaObject Cause
	{
		 get { } //Length: 103
	}

	public int ErrorCode
	{
		 get { } //Length: 103
	}

	public int HttpCode
	{
		 get { } //Length: 103
	}

	public bool OverRetryTimes
	{
		 get { } //Length: 103
	}

	private static StorageException() { }

	public StorageException(AndroidJavaObject javaObject) { }

	public static StorageException FromErrorAndRequestId(int status, string requestId) { }

	public static StorageException FromErrorStatus(int status) { }

	public static StorageException FromException(AndroidJavaObject exception) { }

	public static StorageException FromException(AndroidJavaObject exception, int httpStatusCode) { }

	public static StorageException fromHttpCodeAndRequestId(AndroidJavaObject exception, int httpStatusCode, int httpErrorCode, string requestId) { }

	public static StorageException FromHttpCodeAndRequestId(int httpStatusCode, int httpErrorCode, string requestId) { }

	public AndroidJavaObject get_Cause() { }

	public int get_ErrorCode() { }

	public int get_HttpCode() { }

	public bool get_OverRetryTimes() { }

}
