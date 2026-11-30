namespace PGCompany.NewWeaponSystem.Components;

public sealed class AbsorptionWeaponComponent : WeaponComponent
{
	public bool isAbsorptionActive; //Field offset: 0x58
	public float damageAbsorptionValue; //Field offset: 0x5C

	public AbsorptionWeaponComponent() { }

}
