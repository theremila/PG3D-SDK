namespace UnityEngine.Purchasing.PaymentProviderService;

internal class FieldValidationErrors
{
	internal readonly string Field; //Field offset: 0x10
	internal readonly IReadOnlyList<String> Messages; //Field offset: 0x18

	internal FieldValidationErrors(string field, IReadOnlyList<String> messages) { }

}
