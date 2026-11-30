namespace ExitGames.Client.Photon;

public class Protocol
{
	internal static readonly Dictionary<Type, CustomType> TypeDict; //Field offset: 0x0
	internal static readonly Dictionary<Byte, CustomType> CodeDict; //Field offset: 0x8
	private static readonly Single[] memFloatBlock; //Field offset: 0x10
	private static readonly Byte[] memDeserialize; //Field offset: 0x18

	private static Protocol() { }

	public static void Deserialize(out int value, Byte[] source, ref int offset) { }

	public static void Deserialize(out short value, Byte[] source, ref int offset) { }

	public static void Deserialize(out float value, Byte[] source, ref int offset) { }

	public static void Serialize(short value, Byte[] target, ref int targetOffset) { }

	public static void Serialize(int value, Byte[] target, ref int targetOffset) { }

	public static void Serialize(float value, Byte[] target, ref int targetOffset) { }

	public static bool TryRegisterType(Type type, byte typeCode, SerializeStreamMethod serializeFunction, DeserializeStreamMethod deserializeFunction) { }

}
