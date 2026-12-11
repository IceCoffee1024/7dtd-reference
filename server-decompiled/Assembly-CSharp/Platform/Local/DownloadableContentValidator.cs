using System;

namespace Platform.Local
{
	// Token: 0x02001D3E RID: 7486
	public class DownloadableContentValidator : IEntitlementValidator
	{
		// Token: 0x0600DDD4 RID: 56788 RVA: 0x000027FC File Offset: 0x000009FC
		public void Init(IPlatform _owner)
		{
		}

		// Token: 0x0600DDD5 RID: 56789 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsAvailableOnPlatform(EntitlementSetEnum _dlcSet)
		{
			return false;
		}

		// Token: 0x0600DDD6 RID: 56790 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool HasEntitlement(EntitlementSetEnum _dlcSet)
		{
			return false;
		}

		// Token: 0x0600DDD7 RID: 56791 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsEntitlementPurchasable(EntitlementSetEnum _dlcSet)
		{
			return false;
		}

		// Token: 0x0600DDD8 RID: 56792 RVA: 0x0001FF22 File Offset: 0x0001E122
		public string GetEntitlementSetId(EntitlementSetEnum _entitlementSet)
		{
			return null;
		}

		// Token: 0x0600DDD9 RID: 56793 RVA: 0x004EFDF4 File Offset: 0x004EDFF4
		public DateTime? GetAcquiredDate(EntitlementSetEnum _entitlementSet)
		{
			return null;
		}

		// Token: 0x0600DDDA RID: 56794 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsFetchingEntitlements()
		{
			return false;
		}

		// Token: 0x0600DDDB RID: 56795 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool OpenStore(EntitlementSetEnum _dlcSet, Action<EntitlementSetEnum> _onDlcPurchased)
		{
			return false;
		}
	}
}
