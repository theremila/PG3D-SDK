//Type is in global namespace

[AddComponentMenu("NGUI/Internal/Property Binding")]
[ExecuteInEditMode]
public class PropertyBinding : MonoBehaviour
{
	internal enum 上七七丑丂丌下丛丌 : int
	{
		SourceUpdatesTarget = 0,
		TargetUpdatesSource = 1,
		BiDirectional = 2,
	}

	internal enum 世丁丁丈丈世下东丘 : int
	{
		OnStart = 0,
		OnUpdate = 1,
		OnLateUpdate = 2,
		OnFixedUpdate = 3,
	}

	public PropertyReference source; //Field offset: 0x20
	public PropertyReference target; //Field offset: 0x28
	public 上七七丑丂丌下丛丌 direction; //Field offset: 0x30
	public 世丁丁丈丈世下东丘 update; //Field offset: 0x34
	public bool editMode; //Field offset: 0x38
	private object 丂丛丞丁业上丕丆丆; //Field offset: 0x40

	public PropertyBinding() { }

	private void FixedUpdate() { }

	private void LateUpdate() { }

	private void OnValidate() { }

	private void Start() { }

	private void Update() { }

	[ContextMenu("Update Now")]
	public void UpdateTarget() { }

}
