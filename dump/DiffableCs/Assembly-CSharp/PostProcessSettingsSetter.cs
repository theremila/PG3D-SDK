//Type is in global namespace

[RequireComponent(typeof(PostProcessVolume))]
public sealed class PostProcessSettingsSetter : PGBehaviour
{
	[HideInInspector]
	[SerializeField]
	private PostProcessVolume target; //Field offset: 0x50

	public PostProcessSettingsSetter() { }

	private void OnDestroy() { }

	private void OnValidate() { }

	private void Start() { }

}
