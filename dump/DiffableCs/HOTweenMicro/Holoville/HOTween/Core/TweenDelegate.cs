namespace Holoville.HOTween.Core;

public static class TweenDelegate
{
	internal sealed class EaseFunc : MulticastDelegate
	{

		public EaseFunc(object object, IntPtr method) { }

		public override float Invoke(float elapsed, float startValue, float changeValue, float duration, float overshootOrAmplitude, float period) { }

	}

	public sealed class FilterFunc : MulticastDelegate
	{

		public FilterFunc(object object, IntPtr method) { }

		public override void Invoke(int p_index, bool p_optionalBool) { }

	}

	internal sealed class HOAction : MulticastDelegate
	{

		public HOAction`1(object object, IntPtr method) { }

		public override void Invoke(T p_newValue) { }

	}

	internal sealed class HOFunc : MulticastDelegate
	{

		public HOFunc`1(object object, IntPtr method) { }

		public override T Invoke() { }

	}

	internal sealed class TweenCallback : MulticastDelegate
	{

		public TweenCallback(object object, IntPtr method) { }

		public override void Invoke() { }

	}

	internal sealed class TweenCallbackWParms : MulticastDelegate
	{

		public TweenCallbackWParms(object object, IntPtr method) { }

		public override void Invoke(TweenEvent p_callbackData) { }

	}


}
