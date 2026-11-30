//Type is in global namespace

public class WeaponAnimEffectData
{
	public string animationName; //Field offset: 0x10
	public bool enabled; //Field offset: 0x18
	[Tooltip("Запрещает перезапуск эффекта пока от играет")]
	public bool blockAtPlay; //Field offset: 0x19
	[Tooltip("Должен ли плавно погаснуть при следующей анимации")]
	public bool needFadeAway; //Field offset: 0x1A
	[Tooltip("Количество испускаемых частиц при старте анимации. Если количество частиц не указано, то испольхуется Play а не Emit")]
	public int EmitCount; //Field offset: 0x1C
	public bool isLoop; //Field offset: 0x20
	public ParticleSystem[] particleSystems; //Field offset: 0x28
	[CompilerGenerated]
	private float <animationLength>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <isPlaying>k__BackingField; //Field offset: 0x34

	public float animationLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool isPlaying
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public WeaponAnimEffectData() { }

	[CompilerGenerated]
	public float get_animationLength() { }

	[CompilerGenerated]
	public bool get_isPlaying() { }

	[CompilerGenerated]
	public void set_animationLength(float 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	public void set_isPlaying(bool 丞丟丟上七丗不下丐) { }

}
