namespace PGCompany.NewWeaponSystem.Components;

[DisallowMultipleComponent]
public sealed class BreakoutWeaponComponent : WeaponComponent
{
	[Header("Breakout")]
	[SerializeField]
	[Tooltip("Super-breakout mode — pierces every target on the ray (getAll = true), uses the authored TypeHole instead of the default Standart hole.")]
	private bool isSuperBreakout; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Hole effect drawn at the obstacle when super-breakout finally hits something solid.")]
	private 丟且丗丞丝丕丘丆世 typeHole; //Field offset: 0x5C

	public bool 丈丄丅丝丕且丈丏业
	{
		 get { } //Length: 5
	}

	public 丟且丗丞丝丕丘丆世 丟且丗丞丝丕丘丆世
	{
		 get { } //Length: 4
	}

	public BreakoutWeaponComponent() { }

	public bool get_IsSuperBreakout() { }

	public 丟且丗丞丝丕丘丆世 get_TypeHole() { }

	public 丟且丗丞丝丕丘丆世 ResolveObstacleHole() { }

}
