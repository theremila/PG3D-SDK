namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal class LiveContentAdapterException : LiveContentAdapterException
{
	internal T InnerError; //Field offset: 0x0

	internal LiveContentAdapterException`1(string message, T innerError) { }

}
