//Type is in global namespace

[AddComponentMenu("NGUI/Tween/Tween Volume")]
[RequireComponent(typeof(AudioSource))]
public class TweenVolume : UITweener
{
	[Range(0, 1)]
	public float from; //Field offset: 0x80
	[Range(0, 1)]
	public float to; //Field offset: 0x84
	private AudioSource 七世丛七丞下丏丙丝; //Field offset: 0x88

	[Obsolete("Use 'value' instead")]
	public float 丒丌七且丂丝不不丗
	{
		 get { } //Length: 7
		 set { } //Length: 8
	}

	public AudioSource 业丗东丂丁丂丙一丂
	{
		 get { } //Length: 364
	}

	public float 丞丟丟上七丗不下丐
	{
		 get { } //Length: 140
		 set { } //Length: 144
	}

	public TweenVolume() { }

	public static TweenVolume Begin(GameObject 上且不丌万丒丛一丆, float 上丆丗丙丐丘丅丄丈, float 丐丅万丄丘丕且丁丒) { }

	public AudioSource get_audioSource() { }

	public float get_value() { }

	public float get_volume() { }

	public void set_value(float 丞丟丟上七丗不下丐) { }

	public void set_volume(float 丞丟丟上七丗不下丐) { }

	public virtual void SetEndToCurrentValue() { }

	public virtual void SetStartToCurrentValue() { }

	protected virtual void 丌丅丆丘万丈七丞三(float 三上丐丕丅且丘业且, bool 东丞丆业丒东七丑丒) { }

}
