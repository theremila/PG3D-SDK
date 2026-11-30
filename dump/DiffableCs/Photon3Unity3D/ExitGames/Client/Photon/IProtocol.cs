namespace ExitGames.Client.Photon;

public abstract class IProtocol
{

	internal abstract string protocolType
	{
		internal get { } //Length: 0
	}

	internal abstract Byte[] VersionBytes
	{
		internal get { } //Length: 0
	}

	protected IProtocol() { }

	public abstract object Deserialize(StreamBuffer din, byte type) { }

	public abstract byte DeserializeByte(StreamBuffer din) { }

	public abstract EventData DeserializeEventData(StreamBuffer din) { }

	public abstract OperationRequest DeserializeOperationRequest(StreamBuffer din) { }

	public abstract OperationResponse DeserializeOperationResponse(StreamBuffer stream) { }

	public abstract short DeserializeShort(StreamBuffer din) { }

	internal abstract string get_protocolType() { }

	internal abstract Byte[] get_VersionBytes() { }

	public abstract void Serialize(StreamBuffer dout, object serObject, bool setType) { }

	public Byte[] Serialize(object obj) { }

	public abstract void SerializeEventData(StreamBuffer stream, EventData serObject, bool setType) { }

	public abstract void SerializeOperationRequest(StreamBuffer stream, byte operationCode, Dictionary<Byte, Object> parameters, bool setType) { }

	public abstract void SerializeOperationResponse(StreamBuffer stream, OperationResponse serObject, bool setType) { }

	public abstract void SerializeShort(StreamBuffer dout, short serObject, bool setType) { }

	public abstract void SerializeString(StreamBuffer dout, string serObject, bool setType) { }

}
