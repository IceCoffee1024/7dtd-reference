using System;

// Token: 0x020002E4 RID: 740
public abstract class BaseDialogAction
{
	// Token: 0x1700024C RID: 588
	// (get) Token: 0x0600154F RID: 5455 RVA: 0x00080677 File Offset: 0x0007E877
	// (set) Token: 0x06001550 RID: 5456 RVA: 0x0008067F File Offset: 0x0007E87F
	public string ID { get; set; }

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06001551 RID: 5457 RVA: 0x00080688 File Offset: 0x0007E888
	// (set) Token: 0x06001552 RID: 5458 RVA: 0x00080690 File Offset: 0x0007E890
	public string Value { get; set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06001553 RID: 5459 RVA: 0x00080699 File Offset: 0x0007E899
	// (set) Token: 0x06001554 RID: 5460 RVA: 0x000806A1 File Offset: 0x0007E8A1
	public Dialog OwnerDialog { get; set; }

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06001555 RID: 5461 RVA: 0x000806AA File Offset: 0x0007E8AA
	// (set) Token: 0x06001556 RID: 5462 RVA: 0x000806B2 File Offset: 0x0007E8B2
	public DialogResponse Owner { get; set; }

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06001557 RID: 5463 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual BaseDialogAction.ActionTypes ActionType
	{
		get
		{
			return BaseDialogAction.ActionTypes.AddBuff;
		}
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x000806BB File Offset: 0x0007E8BB
	public BaseDialogAction()
	{
		this.ID = "";
		this.Value = "";
	}

	// Token: 0x06001559 RID: 5465 RVA: 0x000806D9 File Offset: 0x0007E8D9
	[PublicizedFrom(EAccessModifier.Protected)]
	public void CopyValues(BaseDialogAction action)
	{
		action.ID = this.ID;
		action.Value = this.Value;
	}

	// Token: 0x0600155A RID: 5466 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetupAction()
	{
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void PerformAction(EntityPlayer player)
	{
	}

	// Token: 0x0600155C RID: 5468 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseDialogAction Clone()
	{
		return null;
	}

	// Token: 0x020002E5 RID: 741
	public enum ActionTypes
	{
		// Token: 0x04000E4C RID: 3660
		AddBuff,
		// Token: 0x04000E4D RID: 3661
		AddItem,
		// Token: 0x04000E4E RID: 3662
		AddQuest,
		// Token: 0x04000E4F RID: 3663
		CompleteQuest,
		// Token: 0x04000E50 RID: 3664
		Trader,
		// Token: 0x04000E51 RID: 3665
		Voice
	}
}
