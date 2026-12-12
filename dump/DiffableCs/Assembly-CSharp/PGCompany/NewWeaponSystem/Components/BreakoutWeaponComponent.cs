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
	private 丄且丛下专丅丈业丆 typeHole; //Field offset: 0x5C

	public 丄且丛下专丅丈业丆 丄且丛下专丅丈业丆
	{
		 get { } //Length: 4
	}

	public bool 专与丅丌丅世丛丑丙
	{
		 get { } //Length: 5
	}

	public BreakoutWeaponComponent() { }

	public bool get_IsSuperBreakout() { }

	public 丄且丛下专丅丈业丆 get_TypeHole() { }

	public 丄且丛下专丅丈业丆 ResolveObstacleHole() { }

}
