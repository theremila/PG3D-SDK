namespace UnityEngine.Purchasing;

internal enum PaymentOption : int
{
	Unspecified = 0,
	Native = 1,
	Stripe = 2,
	Codapay = 3,
	Webshop = 4,
}
