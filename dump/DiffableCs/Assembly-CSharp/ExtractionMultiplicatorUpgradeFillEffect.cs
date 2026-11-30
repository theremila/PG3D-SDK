//Type is in global namespace

internal sealed class ExtractionMultiplicatorUpgradeFillEffect : PGBehaviour
{
	internal enum 丄下丅丕丌丅不三丟 : int
	{
		Damage = 0,
		Health = 1,
		Wanted = 2,
	}

	public GameObject stateActive; //Field offset: 0x50
	public GameObject stateInactive; //Field offset: 0x58
	public UITexture[] effectIcon; //Field offset: 0x60
	public Texture iconExtractionEffectDamage; //Field offset: 0x68
	public Texture iconExtractionEffectHealth; //Field offset: 0x70
	public Texture iconExtractionEffectWanted; //Field offset: 0x78

	public ExtractionMultiplicatorUpgradeFillEffect() { }

	public void SetEffectIcon(丄下丅丕丌丅不三丟 丑世万丝与上七丗丗) { }

	public void SetState(bool 万丈下丐丄且丈丒三) { }

}
