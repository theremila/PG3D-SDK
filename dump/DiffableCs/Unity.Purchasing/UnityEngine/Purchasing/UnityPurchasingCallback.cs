namespace UnityEngine.Purchasing;

internal sealed class UnityPurchasingCallback : MulticastDelegate
{

	public UnityPurchasingCallback(object object, IntPtr method) { }

	public override void Invoke(IntPtr subjectPtr, IntPtr payloadPtr, int entitlementStatus) { }

}
