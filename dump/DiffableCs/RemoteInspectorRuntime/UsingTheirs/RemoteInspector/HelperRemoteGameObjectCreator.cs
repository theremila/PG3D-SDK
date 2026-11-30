namespace UsingTheirs.RemoteInspector;

public static class HelperRemoteGameObjectCreator
{

	private static RemoteArrayField[] CreateRemoteArrayFieldArray(Component component) { }

	private static RemoteArrayProperty CreateRemoteArrayProperty(Component component, PropertyInfo property) { }

	private static RemoteArrayProperty[] CreateRemoteArrayPropertyArray(Component component) { }

	private static RemoteComponent[] CreateRemoteComponentArray(GameObject gameObject) { }

	private static RemoteField[] CreateRemoteFieldArray(Component component) { }

	public static RemoteGameObject CreateRemoteGameObject(GameObject gameObject, bool includeComponents, bool includeChildren) { }

	private static RemoteProperty CreateRemoteProperty(Component component, PropertyInfo property) { }

	private static RemoteProperty[] CreateRemotePropertyArray(Component component) { }

	private static void GetComponentEnabled(Component component, out bool hasEnabled, out bool enabled) { }

}
