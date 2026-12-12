namespace Rilisoft;

public class AnimationHandler : MonoBehaviour
{
	internal enum 丆丛丒丒丂上丕下丆 : int
	{
		Started = 0,
		Finished = 1,
		Custom1 = 2,
	}

	[CompilerGenerated]
	private sealed class 万不世丏业不丆丕上
	{
		public string animName; //Field offset: 0x10

		public 万不世丏业不丆丕上() { }

		internal bool 丟丏丕丟丁万丛丌丟(AnimationClip c) { }

	}

	[CompilerGenerated]
	private sealed class 不丁丟上专丄与丈丞
	{
		public string clipName; //Field offset: 0x10

		public 不丁丟上专丄与丈丞() { }

		internal bool 丌丄丗七业丟业与一(AnimationClip x) { }

	}

	[CompilerGenerated]
	private sealed class 不丞丆丗丞丒丂专丟
	{
		public string animationName; //Field offset: 0x10
		public 丆丛丒丒丂上丕下丆 toState; //Field offset: 0x18
		public Action callback; //Field offset: 0x20

		public 不丞丆丗丞丒丂专丟() { }

		internal bool 丞且丛东东不丘且业(与丕丌上丌下不上丈 s) { }

	}

	private class 与丕丌上丌下不上丈
	{
		public string 业丂丘丝丄不丛丛一; //Field offset: 0x10
		public Action 且丂与三七丕丗丟丘; //Field offset: 0x18
		public bool 业下丘丆丞丐丌业东; //Field offset: 0x20
		public 丆丛丒丒丂上丕下丆 业丐丈丂丆上丑丙且; //Field offset: 0x24

		public 与丕丌上丌下不上丈() { }

	}

	private List<与丕丌上丌下不上丈> 上丝与一丂专丒丌丌; //Field offset: 0x20
	private List<与丕丌上丌下不上丈> 丆一上万丆世业丒丛; //Field offset: 0x28
	private List<AnimationClip> 与丕丝世一丑丛丂三; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, 丆丛丒丒丂上丕下丆> 且丈丗丐丆一丞丑丆; //Field offset: 0x38

	public event Action<String, 丆丛丒丒丂上丕下丆> 且丈丗丐丆一丞丑丆
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public AnimationHandler() { }

	[CompilerGenerated]
	public void add_OnAnimationEvent(Action<String, 丆丛丒丒丂上丕下丆> 丞丟丙丅下万丒丙七) { }

	public void AddEventToClip(string 丅东东万丄三丝丌丞, float 丄丝且丄丐丅世丐万, string 不与七七东丄丗丈丝, string 丁丘丙丏丙丏万丝世) { }

	public bool AnimationIsExists(string 丙东丛丅丙世且丄七) { }

	private void Awake() { }

	private void CustomCall(string animName_param) { }

	private void Finished(string animationName) { }

	[CompilerGenerated]
	public void remove_OnAnimationEvent(Action<String, 丆丛丒丒丂上丕下丆> 丞丟丙丅下万丒丙七) { }

	private void Started(string animationName) { }

	public void SubscribeTo(string 丕七东丅丁丙丐丛丗, 丆丛丒丒丂上丕下丆 丅丈丝丕丌丆丌丌丏, bool 一七三三丈丈丟万丟, Action 东七下丆且丗东丏丞) { }

	public void Unsubscribe(string 丕七东丅丁丙丐丛丗, 丆丛丒丒丂上丕下丆 丅丈丝丕丌丆丌丌丏, Action 东七下丆且丗东丏丞) { }

	private void 丈业丙与丒世东下丒(string 丕七东丅丁丙丐丛丗, 丆丛丒丒丂上丕下丆 丒丕三丗七且丑丄且) { }

}
