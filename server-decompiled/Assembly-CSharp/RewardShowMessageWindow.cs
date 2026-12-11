using System;
using UnityEngine.Scripting;

// Token: 0x02000A0B RID: 2571
[Preserve]
public class RewardShowMessageWindow : BaseReward
{
	// Token: 0x06004C2D RID: 19501 RVA: 0x001DAD4D File Offset: 0x001D8F4D
	public RewardShowMessageWindow()
	{
		base.HiddenReward = true;
	}

	// Token: 0x06004C2E RID: 19502 RVA: 0x001DAD72 File Offset: 0x001D8F72
	public override void SetupReward()
	{
		base.HiddenReward = true;
	}

	// Token: 0x06004C2F RID: 19503 RVA: 0x001DAD7B File Offset: 0x001D8F7B
	public override void GiveReward(EntityPlayer player)
	{
		XUiC_MessageBoxWindowGroup.ShowOk(LocalPlayerUI.GetUIForPrimaryPlayer().xui, Localization.Get(this.title, false, null), Localization.Get(this.message, false, null), "ui_game_symbol_pen", null, true, true, false);
	}

	// Token: 0x06004C30 RID: 19504 RVA: 0x001DADB0 File Offset: 0x001D8FB0
	public override BaseReward Clone()
	{
		RewardShowMessageWindow rewardShowMessageWindow = new RewardShowMessageWindow();
		base.CopyValues(rewardShowMessageWindow);
		rewardShowMessageWindow.title = this.title;
		rewardShowMessageWindow.message = this.message;
		return rewardShowMessageWindow;
	}

	// Token: 0x06004C31 RID: 19505 RVA: 0x001DADE3 File Offset: 0x001D8FE3
	public override void ParseProperties(DynamicProperties properties)
	{
		base.ParseProperties(properties);
		properties.ParseString(RewardShowMessageWindow.PropMessage, ref this.message);
		properties.ParseString(RewardShowMessageWindow.PropTitle, ref this.title);
	}

	// Token: 0x04003C0E RID: 15374
	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropMessage = "message";

	// Token: 0x04003C0F RID: 15375
	[PublicizedFrom(EAccessModifier.Private)]
	public static string PropTitle = "title";

	// Token: 0x04003C10 RID: 15376
	[PublicizedFrom(EAccessModifier.Private)]
	public string message = "";

	// Token: 0x04003C11 RID: 15377
	[PublicizedFrom(EAccessModifier.Private)]
	public string title = "";
}
