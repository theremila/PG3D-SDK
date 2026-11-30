namespace PGCompany.Sources.Scripts.ScriptableObjects;

[CreateAssetMenu(fileName = "WeaponDataScriptableObject", menuName = "ScriptableObjects/Data/WeaponDataScriptableObject", order = 1)]
public class WeaponDataScriptableObject : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeaponDataScriptableObject 东丄下一七世不丏丈() { }

	}

	private static readonly 世丟七丐丕上专万丘<WeaponDataScriptableObject> s_instance; //Field offset: 0x0
	[SerializeField]
	internal AudioClip ShootToEnemyClip; //Field offset: 0x18
	[SerializeField]
	internal AudioClip KillEnemyClip; //Field offset: 0x20
	[SerializeField]
	[Tooltip("How many times health bar should be showed")]
	internal float TimeToShowHealthBar; //Field offset: 0x28
	[SerializeField]
	[Tooltip("How many times health bar should be showed after got damage")]
	internal float TimeToShowHealthBarAfterDamage; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("Angle for first person camera")]
	internal float AngleShowHealthBarFPS; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Angle for third person camera")]
	internal float AngleShowHealthBarTPS; //Field offset: 0x34
	[SerializeField]
	[Tooltip("Distance when need to show health bar everytime")]
	internal float DistanceShowHealthBarEveryTime; //Field offset: 0x38
	[SerializeField]
	[Tooltip("There will be no change less than the distance of the first element")]
	internal CriticalShootEffectData[] criticalShootEffectData; //Field offset: 0x40
	[Range(-2, 2)]
	[SerializeField]
	[Space(10)]
	[Tooltip("The offset to left OR right (negative is left, positive is right)")]
	internal float offsetRightOrLeftHitCrit; //Field offset: 0x48
	[Range(-2, 2)]
	[SerializeField]
	[Tooltip("The offset to up or down (negative is down, positive is up)")]
	internal float offsetUpOrDownHitCrit; //Field offset: 0x4C
	[SerializeField]
	internal AudioClip HeadshotKillClip; //Field offset: 0x50
	[SerializeField]
	internal AudioClip HeadshotHitClip; //Field offset: 0x58
	[Range(0.01, 1)]
	[SerializeField]
	internal float HitSoundCompressor; //Field offset: 0x60

	internal static WeaponDataScriptableObject Instance
	{
		internal get { } //Length: 111
	}

	private static WeaponDataScriptableObject() { }

	public WeaponDataScriptableObject() { }

	internal static WeaponDataScriptableObject get_Instance() { }

}
