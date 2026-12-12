//Type is in global namespace

internal sealed class PGPlaySound : PGBehaviour
{
	internal enum 丒七丕丛不丄三下丌 : int
	{
		None = 0,
		OnEnable = 1,
		OnDisable = 2,
		OnClick = 3,
		OnPress = 4,
		OnRelease = 5,
	}

	public AudioClip clip; //Field offset: 0x50
	public 丒七丕丛不丄三下丌 trigger; //Field offset: 0x58

	public PGPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 上丝上丏丟丑万丘丂) { }

	internal void 东万三丄丐丘丈丂丗(AudioClip 丝上且丘丆东业丄丄 = null) { }

}
