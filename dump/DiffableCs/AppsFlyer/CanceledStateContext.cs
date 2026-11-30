//Type is in global namespace

[Nullable(0)]
[NullableContext(2)]
public class CanceledStateContext
{
	public DeveloperInitiatedCancellation developerInitiatedCancellation; //Field offset: 0x10
	public ReplacementCancellation replacementCancellation; //Field offset: 0x18
	public SystemInitiatedCancellation systemInitiatedCancellation; //Field offset: 0x20
	public UserInitiatedCancellation userInitiatedCancellation; //Field offset: 0x28

	public CanceledStateContext() { }

}
