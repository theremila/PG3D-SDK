//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent(typeof(AudioSource))]
public class TweenVolume : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private AudioSource 丕丁与丘丅丙且丙丘; //Field offset: 0x88

	public AudioSource 三上丑丐丝丝丝丁丘
	{
		 get { } //Length: 364
	}

	[Obsolete("Use 'value' instead")]
	public float 上丌世丄东丕丂丆专
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public float 丞丟丙丅下万丒丙七
	{
		 get { } //Length: 140
		 set { } //Length: 144
	}

	public TweenVolume() { }

	public static TweenVolume Begin(GameObject 丂丄丝丂业一丝丆丟, float 丆丒丂上丌万丟丗丗, float 业东东与一上业丐一) { }

	public AudioSource get_audioSource() { }

	public float get_value() { }

	public float get_volume() { }

	public void set_value(float 丞丟丙丅下万丒丙七) { }

	public void set_volume(float 丞丟丙丅下万丒丙七) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 世丆丑丛丗丒丅丁三(float 下丞下丙丛且丙丅丛, bool 丘且丆丆丒且三丕丟) { }

}
