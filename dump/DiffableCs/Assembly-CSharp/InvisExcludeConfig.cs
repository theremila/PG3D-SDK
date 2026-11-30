//Type is in global namespace

[CreateAssetMenu(fileName = "InvisExcludeConfig", menuName = "ScriptableObjects/InvisExcludeConfig", order = 10)]
public sealed class InvisExcludeConfig : ScriptableObject
{
	internal class CustomInvisMaterialConfig
	{
		public Material TargetMaterial; //Field offset: 0x10
		public InvisShaderConfig shaderConfig; //Field offset: 0x18
		public bool IsUseCustomInvisMaterial; //Field offset: 0x20
		public Material CustomInvisMaterial; //Field offset: 0x28

		public CustomInvisMaterialConfig() { }

	}

	internal class InvisShaderConfig
	{
		public Shader Shader; //Field offset: 0x10
		public bool isOverrideQueue; //Field offset: 0x18
		public int SrcBlendTransparent; //Field offset: 0x1C
		public int DstBlendTransparent; //Field offset: 0x20
		public int SrcBlendOpaque; //Field offset: 0x24
		public int DstBlendOpaque; //Field offset: 0x28
		[Tooltip("If > 0, the cloned avatar materials with this shader are forced to this render queue (in lobby, armory and matches). Leave 0 to keep the material's own queue.")]
		public int AvatarRenderQueue; //Field offset: 0x2C
		[Tooltip("If > 0, every renderer inside the avatar's bone-spawned effects (e.g. face glow particles) has its material queue forced to this value. Typically set equal to AvatarRenderQueue so the body and its face effects share a depth-sort tier.")]
		public int AvatarEffectRenderQueue; //Field offset: 0x30

		public InvisShaderConfig() { }

	}

	public List<String> MaterialsToExclude; //Field offset: 0x18
	public List<String> ShadersToExclude; //Field offset: 0x20
	[Header("Все шейдеры из списка ниже не будут заменяться для инвиза, у них просто будет включаться прозрачность")]
	public List<InvisShaderConfig> IncludeShaderConfigs; //Field offset: 0x28
	public InvisShaderConfig DefaultInvisConfig; //Field offset: 0x30

	public InvisExcludeConfig() { }

}
