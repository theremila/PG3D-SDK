namespace BestHTTP.SocketIO.Events;

public static class EventNames
{
	public const string Connect; //Field offset: 0x0
	public const string Disconnect; //Field offset: 0x0
	public const string Event; //Field offset: 0x0
	public const string Ack; //Field offset: 0x0
	public const string Error; //Field offset: 0x0
	public const string BinaryEvent; //Field offset: 0x0
	public const string BinaryAck; //Field offset: 0x0
	private static String[] SocketIONames; //Field offset: 0x0
	private static String[] TransportNames; //Field offset: 0x8
	private static String[] BlacklistedEvents; //Field offset: 0x10

	private static EventNames() { }

	public static string GetNameFor(SocketIOEventTypes type) { }

	public static string GetNameFor(TransportEventTypes transEvent) { }

	public static bool IsBlacklisted(string eventName) { }

}
