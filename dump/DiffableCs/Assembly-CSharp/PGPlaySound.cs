//Type is in global namespace

internal sealed class PGPlaySound : PGBehaviour
{
	internal enum 业世丒丑丄丄丑丁丘 : int
	{
		None = 0,
		OnEnable = 1,
		OnDisable = 2,
		OnClick = 3,
		OnPress = 4,
		OnRelease = 5,
	}

	public AudioClip clip; //Field offset: 0x50
	public 业世丒丑丄丄丑丁丘 trigger; //Field offset: 0x58

	public PGPlaySound() { }

	private void OnClick() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(bool 丏不七丁丑丞东丁下) { }

	internal void 七业东丝业与丐丛专(AudioClip 东丘丁丑丑丞与丟丆 = null) { }

}
