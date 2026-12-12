//Type is in global namespace

[RequireComponent(typeof(Renderer))]
internal sealed class PlatformDependentMaterial : PlatformDependent
{
	[SerializeField]
	private Material[] MobileMats; //Field offset: 0x28
	[SerializeField]
	private Material[] PCMats; //Field offset: 0x30
	private Renderer 上世业且丁丝且丆丘; //Field offset: 0x38

	public PlatformDependentMaterial() { }

	public virtual void Apply(bool 丟不丌七丏丟世丕丕) { }

	private void OnValidate() { }

	private void 专世丙一上丏丏丑丈(Material[] 丞丘丂丛丘三丝一与) { }

}
