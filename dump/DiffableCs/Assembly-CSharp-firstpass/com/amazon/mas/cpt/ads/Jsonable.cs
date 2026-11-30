namespace com.amazon.mas.cpt.ads;

public abstract class Jsonable
{

	protected Jsonable() { }

	public static void CheckForErrors(Dictionary<String, Object> jsonMap) { }

	public abstract Dictionary<String, Object> GetObjectDictionary() { }

	public static List<Object> unrollObjectIntoList(List<T> obj) { }

	public static Dictionary<String, Object> unrollObjectIntoMap(Dictionary<String, T> obj) { }

}
