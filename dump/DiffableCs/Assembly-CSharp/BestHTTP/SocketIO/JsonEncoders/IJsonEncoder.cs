namespace BestHTTP.SocketIO.JsonEncoders;

public interface IJsonEncoder
{

	public List<Object> Decode(string json) { }

	public string Encode(List<Object> obj) { }

	public string EncodeNoSquareBraces(List<Object> obj) { }

}
