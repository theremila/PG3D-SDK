//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Property Binding")]
[ExecuteInEditMode]
public class PropertyBinding : MonoBehaviour
{
	internal enum 且上丕东丟万东丁业 : int
	{
		SourceUpdatesTarget = 0,
		TargetUpdatesSource = 1,
		BiDirectional = 2,
	}

	internal enum 丕丈七丞世丘丏丑丟 : int
	{
		OnStart = 0,
		OnUpdate = 1,
		OnLateUpdate = 2,
		OnFixedUpdate = 3,
	}

	public PropertyReference source; //Field offset: 0x20
	public PropertyReference target; //Field offset: 0x28
	public 且上丕东丟万东丁业 direction; //Field offset: 0x30
	public 丕丈七丞世丘丏丑丟 update; //Field offset: 0x34
	public bool editMode; //Field offset: 0x38
	private object 丅且上世下且业世丌; //Field offset: 0x40

	public PropertyBinding() { }

	private void FixedUpdate() { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	[ContextMenu("Update Now")]
	public void UpdateTarget() { }

}
