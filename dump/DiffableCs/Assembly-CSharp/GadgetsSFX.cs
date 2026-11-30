//Type is in global namespace

public class GadgetsSFX : MonoBehaviour
{
	internal class NamedBurningEffect
	{
		public string name; //Field offset: 0x10
		public PlayGadgetSFX effect; //Field offset: 0x18

		public NamedBurningEffect() { }

	}

	public BlindEffectsController blindEffects; //Field offset: 0x20
	public HealEffectsController healEffects; //Field offset: 0x28
	public PlayGadgetSFX timeTravelEffect; //Field offset: 0x30
	public PlayGadgetSFX burningEffect; //Field offset: 0x38
	public PlayGadgetSFX reviveEffect; //Field offset: 0x40
	public PlayGadgetSFX healEffect; //Field offset: 0x48
	public PlayGadgetSFX pandoraSuccessEffect; //Field offset: 0x50
	public PlayGadgetSFX pandoraFailEffect; //Field offset: 0x58
	public PlayGadgetSFX disablerEffect; //Field offset: 0x60
	public PlayGadgetSFX blackMarkEffect; //Field offset: 0x68
	public PlayGadgetSFX medStationEffect; //Field offset: 0x70
	public PlayGadgetSFX medWeaponEffect; //Field offset: 0x78
	public PlayGadgetSFX shieldEffect; //Field offset: 0x80
	public PlayGadgetSFX drumEffect; //Field offset: 0x88
	public PlayGadgetSFX frozeEffect; //Field offset: 0x90
	public PlayGadgetSFX bleedEffect; //Field offset: 0x98
	public PlayGadgetSFX poisonEffect; //Field offset: 0xA0
	public PlayGadgetSFX snowmanEffect; //Field offset: 0xA8
	public PlayGadgetSFX charmEffect; //Field offset: 0xB0
	public PlayGadgetSFX sniperTeleportEffect; //Field offset: 0xB8
	public PlayGadgetSFX outOfZoneEffect; //Field offset: 0xC0
	public PlayGadgetSFX jumpDisabled; //Field offset: 0xC8
	public PlayGadgetSFX polymorph; //Field offset: 0xD0
	public PlayGadgetSFX loseFlag; //Field offset: 0xD8
	public PlayGadgetSFX energyShield; //Field offset: 0xE0
	public PlayGadgetSFX stoneSkin; //Field offset: 0xE8
	public PlayGadgetSFX luckyCase; //Field offset: 0xF0
	public PlayGadgetSFX bloodThirst; //Field offset: 0xF8
	public PlayGadgetSFX vampire; //Field offset: 0x100
	public GameObject deniedEffect; //Field offset: 0x108
	public GameObject deniedScreenEffect; //Field offset: 0x110
	public GameObject xrayScreenEffect; //Field offset: 0x118
	public PlayGadgetSFX astralGadgetScreenEffect; //Field offset: 0x120
	public PlayGadgetSFX highlightEnemies; //Field offset: 0x128
	public PlayGadgetSFX damageBoostEffect; //Field offset: 0x130
	public PlayGadgetSFX weaknessEffect; //Field offset: 0x138
	public PlayGadgetSFX lightningEffect; //Field offset: 0x140
	public PlayGadgetSFX damageBoostForKillsEffect; //Field offset: 0x148
	public UIBasicSprite damageBoostVignetteSprite; //Field offset: 0x150
	public GameObject damageBoostBuffStatic; //Field offset: 0x158
	public UIBasicSprite damageBoostVignetteStaticSprite; //Field offset: 0x160
	public PlayGadgetSFX becomeMonster; //Field offset: 0x168
	public PlayGadgetSFX becomeHunter; //Field offset: 0x170
	public PlayGadgetSFX immortalityEffect; //Field offset: 0x178
	public PlayGadgetSFX consumableAidEffect; //Field offset: 0x180
	public PlayGadgetSFX consumableArmorPlateEffect; //Field offset: 0x188
	public PlayGadgetSFX electricShock; //Field offset: 0x190
	public PlayGadgetSFX portalGrenadeFail; //Field offset: 0x198
	public GameObject cameraSFX; //Field offset: 0x1A0
	public UITexture cameraSFXTexture; //Field offset: 0x1A8
	public PlayGadgetSFX invictibleRushEffect; //Field offset: 0x1B0
	public NamedBurningEffect[] customBurningEffects; //Field offset: 0x1B8

	public GadgetsSFX() { }

	public PlayGadgetSFX GetCustomBurningEffect(string 丐下丄丆丏世丁一一) { }

}
