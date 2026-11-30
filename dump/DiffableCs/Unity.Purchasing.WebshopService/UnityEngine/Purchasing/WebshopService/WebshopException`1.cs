namespace UnityEngine.Purchasing.WebshopService;

internal class WebshopException : WebshopException
{
	internal T InnerError; //Field offset: 0x0

	internal WebshopException`1(string message, T innerError) { }

}
