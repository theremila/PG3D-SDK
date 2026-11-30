namespace HuaweiMobileServices.Utils;

public class CommonCode
{
	internal class ErrorCode
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
		public static readonly int ARGUMENTS_INVALID; //Field offset: 0x8
		public static readonly int INTERNAL_ERROR; //Field offset: 0xC
		public static readonly int NAMING_INVALID; //Field offset: 0x10
		public static readonly int CLIENT_API_INVALID; //Field offset: 0x14
		public static readonly int EXECUTE_TIMEOUT; //Field offset: 0x18
		public static readonly int NOT_IN_SERVICE; //Field offset: 0x1C
		public static readonly int SESSION_INVALID; //Field offset: 0x20
		public static readonly int HMS_VERSION_CONFIGER_INVALID; //Field offset: 0x24

		private static ErrorCode() { }

		public ErrorCode() { }

	}

	internal class StatusCode
	{
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
		public static readonly int API_UNAVAILABLE; //Field offset: 0x8
		public static readonly int API_CLIENT_EXPIRED; //Field offset: 0xC

		private static StatusCode() { }

		public StatusCode() { }

	}

	private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
	public static readonly int OK; //Field offset: 0x8
	public static readonly int ERROR; //Field offset: 0xC
	public static readonly int UNBIND_SERVICE; //Field offset: 0x10

	private static CommonCode() { }

	public CommonCode() { }

}
