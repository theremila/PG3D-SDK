namespace Rilisoft;

public class AnimationHandler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class 下丅不业丆不丕丑丌
	{
		public string animationName; //Field offset: 0x10
		public 丟三丑与丒丛专丕丘 toState; //Field offset: 0x18
		public Action callback; //Field offset: 0x20

		public 下丅不业丆不丕丑丌() { }

		internal bool 七丟丝丄丄丌丄东上(丏丂丂下丄丐万丑世 s) { }

	}

	[CompilerGenerated]
	private sealed class 与丄丅丑下七不丐丞
	{
		public string animName; //Field offset: 0x10

		public 与丄丅丑下七不丐丞() { }

		internal bool 专七且丒丄不丁上丒(AnimationClip c) { }

	}

	private class 丏丂丂下丄丐万丑世
	{
		public string 丗与专且丝且世万丌; //Field offset: 0x10
		public Action 丌丈丙丕与丐东业丝; //Field offset: 0x18
		public bool 丐一业世丆丁三丛上; //Field offset: 0x20
		public 丟三丑与丒丛专丕丘 丏丒不东东丈与业丌; //Field offset: 0x24

		public 丏丂丂下丄丐万丑世() { }

	}

	[CompilerGenerated]
	private sealed class 丗丌下上丅丟世丒丛
	{
		public string clipName; //Field offset: 0x10

		public 丗丌下上丅丟世丒丛() { }

		internal bool 丛世下丂一丙丐丆业(AnimationClip x) { }

	}

	internal enum 丟三丑与丒丛专丕丘 : int
	{
		Started = 0,
		Finished = 1,
		Custom1 = 2,
	}

	private List<丏丂丂下丄丐万丑世> 世一三东不三世丈丑; //Field offset: 0x20
	private List<丏丂丂下丄丐万丑世> 丝丛东丗丂丈且且世; //Field offset: 0x28
	private List<AnimationClip> 七且丛丟丛丂丘丌丌; //Field offset: 0x30
	[CompilerGenerated]
	private Action<String, 丟三丑与丒丛专丕丘> 万且万丑丒丕与丝丘; //Field offset: 0x38

	public event Action<String, 丟三丑与丒丛专丕丘> 万且万丑丒丕与丝丘
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public AnimationHandler() { }

	[CompilerGenerated]
	public void add_OnAnimationEvent(Action<String, 丟三丑与丒丛专丕丘> 丞丟丟上七丗不下丐) { }

	public void AddEventToClip(string 丅丛丈丐丛丌丄丌丘, float 丅丌丄丄丒丆丑且业, string 东丌丟三丁丙丅丗与, string 业丕丆且丞与万上丈) { }

	public bool AnimationIsExists(string 丄三丕不七与丁丆丐) { }

	private void Awake() { }

	private void CustomCall(string animName_param) { }

	private void Finished(string animationName) { }

	[CompilerGenerated]
	public void remove_OnAnimationEvent(Action<String, 丟三丑与丒丛专丕丘> 丞丟丟上七丗不下丐) { }

	private void Started(string animationName) { }

	public void SubscribeTo(string 东且一一丙丐丆不世, 丟三丑与丒丛专丕丘 丑下丌丑不丂丟丂七, bool 七万丂且丆丈一丗不, Action 丑一丁丒丈丂丕丛丘) { }

	public void Unsubscribe(string 东且一一丙丐丆不世, 丟三丑与丒丛专丕丘 丑下丌丑不丂丟丂七, Action 丑一丁丒丈丂丕丛丘) { }

	private void 与丐丒东万丄丁东丘(string 东且一一丙丐丆不世, 丟三丑与丒丛专丕丘 丗丁丈丒丕三丗东丅) { }

}
