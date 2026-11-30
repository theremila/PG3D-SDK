namespace PGCompany.AuthorizationScene;

internal static class 世且三丁丐下专丛丙
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Task`1<HashSet`1<String>>> <>9__4_0; //Field offset: 0x8
		public static Func<Single> <>9__4_1; //Field offset: 0x10
		public static Func<Single> <>9__4_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float 丅上下丒丂不丅丗丂() { }

		internal Task<HashSet`1<String>> 丆专丞七七丕丈东丅() { }

		internal float 丏专丘东丆丗丗万一() { }

	}

	[CompilerGenerated]
	private sealed class 一丈万丟世一且上丆 : IEnumerator<ValueTuple`2<Single, 丟丐专三丑丄不上且>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ValueTuple<Single, 丟丐专三丑丄不上且> <>2__current; //Field offset: 0x14
		private IEnumerator<HashSet`1<String>> <getServerSlotsListCoroutine>5__2; //Field offset: 0x20
		private HashSet<String> <serverSlots>5__3; //Field offset: 0x28
		private Nullable<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>> <synchronizeSlotsResult>5__4; //Field offset: 0x30
		private int <attempt>5__5; //Field offset: 0x50
		private IEnumerator<Nullable`1<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>>> <synchronizeSlotsCoroutine>5__6; //Field offset: 0x58

		private override ValueTuple<Single, 丟丐专三丑丄不上且> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 69
		}

		[DebuggerHidden]
		public 一丈万丟世一且上丆(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override ValueTuple<Single, 丟丐专三丑丄不上且> System.Collections.Generic.IEnumerator<(System.Single,PGCompany.AuthorizationScene.EnabledProgressSynchronization.Fail)>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	private sealed class 万上丑丄且一且三丘
	{
		public object progressSyncControllerDoSyncSafeLock; //Field offset: 0x10
		public Nullable<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>> result; //Field offset: 0x18

		public 万上丑丄且一且三丘() { }

		internal void 丆七七丈丗丞丞三丑(bool _) { }

		internal void 世丈专丏丐丘丘七丌() { }

		internal void 世专业与丅业丗丒丈() { }

		internal void 丛丛丏丙丁七丟丞与(丑丁与丟丘丑专与丒 reason, int errCode) { }

	}

	[CompilerGenerated]
	private sealed class 丑丄世丛丕世上丑丗 : IEnumerator<Nullable`1<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private Nullable<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>> <>2__current; //Field offset: 0x18
		public HashSet<String> serverSlots; //Field offset: 0x38
		private 万上丑丄且一且三丘 <>8__1; //Field offset: 0x40
		private float <sentAt>5__2; //Field offset: 0x48

		private override Nullable<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 19
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 78
		}

		[DebuggerHidden]
		public 丑丄世丛丕世上丑丗(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override Nullable<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>> System.Collections.Generic.IEnumerator<PGCompany.OperationResult<Progress.SyncFailedReason>?>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public enum 丟丐专三丑丄不上且 : int
	{
		None = 0,
		Other = 1,
		ServerVersionIsGreater = 2,
		ProgressDisabled = 3,
		RequestContainsNotExistingSlot = 4,
		ProgressNotCreated = 5,
		SyncTimeout = 6,
	}

	private const int 丘丒丒三丐下三三东; //Field offset: 0x0
	internal const float 丗与与三七丑业丛丆; //Field offset: 0x0

	[IteratorStateMachine(typeof(一丈万丟世一且上丆))]
	internal static IEnumerator<ValueTuple`2<Single, 丟丐专三丑丄不上且>> 丆专东丁世丂丅丈万() { }

	[IteratorStateMachine(typeof(丑丄世丛丕世上丑丗))]
	internal static IEnumerator<Nullable`1<丆丆七下丝丆丑七丒<丑丁与丟丘丑专与丒>>> 上下丒下丛七三业丄(HashSet<String> 一丏丝丑丆丘丏丅丛) { }

	internal static bool 不万一万丏丆万丕丆(float 丅世丕丛丝不且丒丝, float 丆专丏丛专丕丏丙东, float 丘且丟丒业丗丘东丐) { }

	internal static IEnumerator<HashSet`1<String>> 与丞业丞且丅且丐业() { }

}
