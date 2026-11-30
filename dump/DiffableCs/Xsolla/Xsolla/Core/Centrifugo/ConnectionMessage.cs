namespace Xsolla.Core.Centrifugo;

internal class ConnectionMessage
{
	public ConnectCommand connect; //Field offset: 0x10
	public int id; //Field offset: 0x18

	public ConnectionMessage() { }

}
