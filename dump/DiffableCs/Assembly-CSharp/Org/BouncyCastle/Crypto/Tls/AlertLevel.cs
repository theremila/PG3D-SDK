namespace Org.BouncyCastle.Crypto.Tls;

public abstract class AlertLevel
{
	public const byte warning; //Field offset: 0x0
	public const byte fatal; //Field offset: 0x0

	protected AlertLevel() { }

	public static string GetName(byte alertDescription) { }

	public static string GetText(byte alertDescription) { }

}
