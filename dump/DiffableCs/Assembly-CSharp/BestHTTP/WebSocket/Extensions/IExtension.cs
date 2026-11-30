namespace BestHTTP.WebSocket.Extensions;

public interface IExtension
{

	public void AddNegotiation(HTTPRequest request) { }

	public Byte[] Decode(byte header, Byte[] data) { }

	public Byte[] Encode(WebSocketFrame writer) { }

	public byte GetFrameHeader(WebSocketFrame writer, byte inFlag) { }

	public bool ParseNegotiation(WebSocketResponse resp) { }

}
