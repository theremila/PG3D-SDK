//Type is in global namespace

[RequireComponent(typeof(Renderer))]
internal sealed class PlatformDependentMaterial : PlatformDependent
{
	[SerializeField]
	private Material[] MobileMats; //Field offset: 0x28
	[SerializeField]
	private Material[] PCMats; //Field offset: 0x30
	private Renderer 下丑丞丛丛丏世丐丆; //Field offset: 0x38

	public PlatformDependentMaterial() { }

	public virtual void Apply(bool 丆一万东丆丝专专世) { }

	private void OnValidate() { }

	private void 丞东且丟丌丙丆三丁(Material[] 世丑丛丏世世丌丂丆) { }

}
