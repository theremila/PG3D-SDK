namespace Prime31;

public interface IJsonSerializerStrategy
{

	public bool serializeNonPrimitiveObject(object input, out object output) { }

}
