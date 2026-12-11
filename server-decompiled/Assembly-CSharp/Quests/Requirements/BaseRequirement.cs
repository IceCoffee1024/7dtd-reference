using System;

namespace Quests.Requirements
{
	// Token: 0x02001912 RID: 6418
	public abstract class BaseRequirement
	{
		// Token: 0x170018E8 RID: 6376
		// (get) Token: 0x0600C58F RID: 50575 RVA: 0x0048B9A8 File Offset: 0x00489BA8
		// (set) Token: 0x0600C590 RID: 50576 RVA: 0x0048B9B0 File Offset: 0x00489BB0
		public string ID { get; set; }

		// Token: 0x170018E9 RID: 6377
		// (get) Token: 0x0600C591 RID: 50577 RVA: 0x0048B9B9 File Offset: 0x00489BB9
		// (set) Token: 0x0600C592 RID: 50578 RVA: 0x0048B9C1 File Offset: 0x00489BC1
		public string Value { get; set; }

		// Token: 0x170018EA RID: 6378
		// (get) Token: 0x0600C593 RID: 50579 RVA: 0x0048B9CA File Offset: 0x00489BCA
		// (set) Token: 0x0600C594 RID: 50580 RVA: 0x0048B9D2 File Offset: 0x00489BD2
		public bool Complete
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170018EB RID: 6379
		// (get) Token: 0x0600C595 RID: 50581 RVA: 0x0048B9DB File Offset: 0x00489BDB
		// (set) Token: 0x0600C596 RID: 50582 RVA: 0x0048B9E3 File Offset: 0x00489BE3
		public Quest OwnerQuest { get; set; }

		// Token: 0x170018EC RID: 6380
		// (get) Token: 0x0600C597 RID: 50583 RVA: 0x0048B9EC File Offset: 0x00489BEC
		// (set) Token: 0x0600C598 RID: 50584 RVA: 0x0048B9F4 File Offset: 0x00489BF4
		public QuestClass Owner { get; set; }

		// Token: 0x170018ED RID: 6381
		// (get) Token: 0x0600C599 RID: 50585 RVA: 0x0048B9FD File Offset: 0x00489BFD
		// (set) Token: 0x0600C59A RID: 50586 RVA: 0x0048BA05 File Offset: 0x00489C05
		public string Description
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170018EE RID: 6382
		// (get) Token: 0x0600C59B RID: 50587 RVA: 0x0048BA0E File Offset: 0x00489C0E
		// (set) Token: 0x0600C59C RID: 50588 RVA: 0x0048BA16 File Offset: 0x00489C16
		public string StatusText
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170018EF RID: 6383
		// (get) Token: 0x0600C59D RID: 50589 RVA: 0x0048BA1F File Offset: 0x00489C1F
		// (set) Token: 0x0600C59E RID: 50590 RVA: 0x0048BA27 File Offset: 0x00489C27
		public int Phase { get; set; }

		// Token: 0x0600C59F RID: 50591 RVA: 0x0048BA30 File Offset: 0x00489C30
		public virtual void HandleVariables()
		{
			this.ID = this.OwnerQuest.ParseVariable(this.ID);
			this.Value = this.OwnerQuest.ParseVariable(this.Value);
		}

		// Token: 0x0600C5A0 RID: 50592 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void SetupRequirement()
		{
		}

		// Token: 0x0600C5A1 RID: 50593 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool CheckRequirement()
		{
			return false;
		}

		// Token: 0x0600C5A2 RID: 50594 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual BaseRequirement Clone()
		{
			return null;
		}

		// Token: 0x0600C5A3 RID: 50595 RVA: 0x0000640C File Offset: 0x0000460C
		[PublicizedFrom(EAccessModifier.Protected)]
		public BaseRequirement()
		{
		}

		// Token: 0x040095D9 RID: 38361
		public DynamicProperties Properties;

		// Token: 0x02001913 RID: 6419
		public enum RequirementTypes
		{
			// Token: 0x040095DB RID: 38363
			Buff,
			// Token: 0x040095DC RID: 38364
			Holding,
			// Token: 0x040095DD RID: 38365
			Level,
			// Token: 0x040095DE RID: 38366
			Wearing
		}
	}
}
