namespace Xsolla.Core;

internal static class ErrorTypeParser
{

	private static ErrorType BuyCartErrors(string code) { }

	private static ErrorType BuyItemErrors(string code) { }

	private static ErrorType CartErrors(string code) { }

	private static ErrorType CommonErrors(string code) { }

	private static ErrorType ConsumeItemErrors(string code) { }

	private static ErrorType CouponErrors(string code) { }

	private static Func<String, ErrorType> GetErrorTypeParser(ErrorGroup errorGroup) { }

	private static ErrorType ItemsListErrors(string code) { }

	private static ErrorType LoginErrors(string code) { }

	private static ErrorType OrderStatusErrors(string code) { }

	private static ErrorType RegistrationErrors(string code) { }

	private static ErrorType ResetPasswordErrors(string code) { }

	private static ErrorType TokenErrors(string code) { }

	public static bool TryGetCommonType(string code, out ErrorType errorType) { }

	public static bool TryGetSpecificType(string code, ErrorGroup errorGroup, out ErrorType errorType) { }

}
