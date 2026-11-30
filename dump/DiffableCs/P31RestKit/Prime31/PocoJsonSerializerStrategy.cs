namespace Prime31;

public class PocoJsonSerializerStrategy : IJsonSerializerStrategy
{
	private static readonly String[] Iso8601Format; //Field offset: 0x0
	internal CacheResolver cacheResolver; //Field offset: 0x10

	private static PocoJsonSerializerStrategy() { }

	public PocoJsonSerializerStrategy() { }

	protected override void buildMap(Type type, SafeDictionary<String, MemberMap> memberMaps) { }

	protected override object serializeEnum(Enum p) { }

	public override bool serializeNonPrimitiveObject(object input, out object output) { }

	protected override bool trySerializeKnownTypes(object input, out object output) { }

	protected override bool trySerializeUnknownTypes(object input, out object output) { }

}
