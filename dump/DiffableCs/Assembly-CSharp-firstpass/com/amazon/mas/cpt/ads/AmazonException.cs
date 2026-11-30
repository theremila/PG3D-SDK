namespace com.amazon.mas.cpt.ads;

public class AmazonException : ApplicationException
{

	public AmazonException() { }

	public AmazonException(string message) { }

	public AmazonException(string message, Exception inner) { }

	protected AmazonException(SerializationInfo info, StreamingContext context) { }

}
