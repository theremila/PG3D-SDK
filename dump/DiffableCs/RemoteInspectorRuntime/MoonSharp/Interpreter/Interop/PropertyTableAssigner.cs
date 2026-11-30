namespace MoonSharp.Interpreter.Interop;

internal class PropertyTableAssigner : IPropertyTableAssigner
{
	private Type m_Type; //Field offset: 0x10
	private Dictionary<String, PropertyInfo> m_PropertyMap; //Field offset: 0x18
	private Dictionary<Type, IPropertyTableAssigner> m_SubAssigners; //Field offset: 0x20

	public PropertyTableAssigner(Type type, String[] expectedMissingProperties) { }

	public void AddExpectedMissingProperty(string name) { }

	public void AssignObject(object obj, Table data) { }

	private void AssignProperty(object obj, string name, DynValue value) { }

	private override void MoonSharp.Interpreter.Interop.IPropertyTableAssigner.AssignObjectUnchecked(object obj, Table data) { }

	public void SetSubassignerForType(Type propertyType, IPropertyTableAssigner assigner) { }

	private bool TryAssignProperty(object obj, string name, DynValue value) { }

}
