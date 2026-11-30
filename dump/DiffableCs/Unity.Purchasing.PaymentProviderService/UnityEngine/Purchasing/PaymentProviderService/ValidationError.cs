namespace UnityEngine.Purchasing.PaymentProviderService;

internal class ValidationError : HttpError
{
	internal readonly IReadOnlyList<FieldValidationErrors> Errors; //Field offset: 0x18

	internal ValidationError(IReadOnlyList<FieldValidationErrors> errors, long responseCode) { }

}
