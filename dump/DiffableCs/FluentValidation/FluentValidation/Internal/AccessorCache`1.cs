namespace FluentValidation.Internal;

public static class AccessorCache
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public Expression<Func`2<T, TProperty>> expression; //Field offset: 0x0

		public <>c__DisplayClass1_0`1() { }

		internal Delegate <GetCachedAccessor>b__0(Key<T> k) { }

	}

	private class Key
	{
		private readonly MemberInfo _memberInfo; //Field offset: 0x0
		private readonly string _expressionDebugView; //Field offset: 0x0

		public Key(MemberInfo member, Expression expression) { }

		protected bool Equals(Key<T> other) { }

		public virtual bool Equals(object obj) { }

		public virtual int GetHashCode() { }

	}

	private static readonly ConcurrentDictionary<Key<T>, Delegate> _cache; //Field offset: 0x0

	private static AccessorCache`1() { }

	public static Func<T, TProperty> GetCachedAccessor(MemberInfo member, Expression<Func`2<T, TProperty>> expression, bool bypassCache = false) { }

}
