using System;

namespace Platform
{
	// Token: 0x02001BDA RID: 7130
	public interface IEntitlementValidator
	{
		// Token: 0x0600D4F2 RID: 54514
		void Init(IPlatform _owner);

		// Token: 0x0600D4F3 RID: 54515
		bool HasEntitlement(EntitlementSetEnum _entitlementSet);

		// Token: 0x0600D4F4 RID: 54516
		bool IsAvailableOnPlatform(EntitlementSetEnum _entitlementSet);

		// Token: 0x0600D4F5 RID: 54517
		bool IsEntitlementPurchasable(EntitlementSetEnum _entitlementSet);

		// Token: 0x0600D4F6 RID: 54518
		string GetEntitlementSetId(EntitlementSetEnum _entitlementSet);

		// Token: 0x0600D4F7 RID: 54519
		DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet);

		// Token: 0x0600D4F8 RID: 54520
		bool IsFetchingEntitlements();

		// Token: 0x0600D4F9 RID: 54521
		bool OpenStore(EntitlementSetEnum _entitlementSet, Action<EntitlementSetEnum> _onPurchased);
	}
}
