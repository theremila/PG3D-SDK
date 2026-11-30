namespace Org.BouncyCastle.Utilities.Collections;

public abstract class CollectionUtilities
{

	protected CollectionUtilities() { }

	public static void AddRange(IList to, IEnumerable range) { }

	public static bool CheckElementsAreOfType(IEnumerable e, Type t) { }

	public static IDictionary ReadOnly(IDictionary d) { }

	public static IList ReadOnly(IList l) { }

	public static ISet ReadOnly(ISet s) { }

	public static string ToString(IEnumerable c) { }

}
