namespace Rilisoft;

internal class FlyingPetEngine : PetEngine
{
	[CompilerGenerated]
	private sealed class <CheckIsMoving>d__20 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public FlyingPetEngine <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <CheckIsMoving>d__20(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private class PetMoveToOwnerState : 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且>
	{
		private const float _resetMonitorInterval; //Field offset: 0x0
		private float _resetMonitorTimeElapsed; //Field offset: 0x20
		private FlyingPetEngine ctx; //Field offset: 0x28

		internal PetMoveToOwnerState(FlyingPetEngine context) { }

		[CompilerGenerated]
		private Vector3 <In>b__4_0() { }

		public virtual void In(丞丅世且丐丞丁丆且 fromState) { }

		public virtual void Out(丞丅世且丐丞丁丆且 toState) { }

		public virtual void Update() { }

	}

	private class PetMoveToTargetState : 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且>
	{
		private const float _resetMonitorInterval; //Field offset: 0x0
		private float _resetMonitorTimeElapsed; //Field offset: 0x20
		private FlyingPetEngine ctx; //Field offset: 0x28

		internal PetMoveToTargetState(FlyingPetEngine context) { }

		[CompilerGenerated]
		private Vector3 <In>b__4_0() { }

		public virtual void In(丞丅世且丐丞丁丆且 fromState) { }

		public virtual void Out(丞丅世且丐丞丁丆且 toState) { }

		public virtual void Update() { }

	}

	private const float _unwaikableTeleportTime; //Field offset: 0x0
	private Coroutine _checkIsMoving; //Field offset: 0x238
	private TargetPositionMonitor _posMonVal; //Field offset: 0x240
	private float _unwaikableElapsedTime; //Field offset: 0x248
	[SerializeField]
	protected Collider CollisionCollider; //Field offset: 0x250
	[SerializeField]
	protected bool IgnoreWalls; //Field offset: 0x258

	internal virtual Vector3 MovePosition
	{
		internal get { } //Length: 198
	}

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> MoveToOwnerState
	{
		 get { } //Length: 84
	}

	protected virtual Nullable<Vector3> MoveToTargetPosition
	{
		 get { } //Length: 328
	}

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> MoveToTargetState
	{
		 get { } //Length: 84
	}

	private TargetPositionMonitor TargetPosMon
	{
		private get { } //Length: 205
	}

	public FlyingPetEngine() { }

	[IteratorStateMachine(typeof(<CheckIsMoving>d__20))]
	private IEnumerator CheckIsMoving() { }

	private void CheckIsMovingStart() { }

	private void CheckIsMovingStop() { }

	internal virtual Vector3 get_MovePosition() { }

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> get_MoveToOwnerState() { }

	protected virtual Nullable<Vector3> get_MoveToTargetPosition() { }

	protected virtual 丌丛丌丆丂丂丕不丁<丞丅世且丐丞丁丆且, 丞丅世且丐丞丁丆且> get_MoveToTargetState() { }

	private TargetPositionMonitor get_TargetPosMon() { }

	protected virtual void InitSM() { }

	protected void Move() { }

	public virtual void SetCollidersEnabled(bool enabled) { }

	public virtual void StopEngine() { }

	protected virtual void Update() { }

}
