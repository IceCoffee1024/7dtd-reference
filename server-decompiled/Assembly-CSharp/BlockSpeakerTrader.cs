using System;
using Audio;
using UnityEngine.Scripting;

// Token: 0x02000153 RID: 339
[Preserve]
public class BlockSpeakerTrader : Block
{
	// Token: 0x0600095B RID: 2395 RVA: 0x00040D20 File Offset: 0x0003EF20
	public override void Init()
	{
		base.Init();
		if (base.Properties.Values.ContainsKey("OpenSound"))
		{
			this.openSound = base.Properties.Values["OpenSound"];
		}
		if (base.Properties.Values.ContainsKey("CloseSound"))
		{
			this.closeSound = base.Properties.Values["CloseSound"];
		}
		if (base.Properties.Values.ContainsKey("WarningSound"))
		{
			this.warningSound = base.Properties.Values["WarningSound"];
		}
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x00040DCC File Offset: 0x0003EFCC
	public void PlayOpen(Vector3i _blockPos, EntityTrader _trader)
	{
		string text = this.openSound;
		if (string.IsNullOrEmpty(text))
		{
			text = ((_trader != null) ? (_trader.NPCInfo.VoiceSet + "_announce_open") : "");
		}
		if (text != "")
		{
			Manager.BroadcastPlay(_blockPos.ToVector3(), text, 0f);
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x00040E30 File Offset: 0x0003F030
	public void PlayClose(Vector3i _blockPos, EntityTrader _trader)
	{
		string text = this.closeSound;
		if (string.IsNullOrEmpty(text))
		{
			text = ((_trader != null) ? (_trader.NPCInfo.VoiceSet + "_announce_closed") : "");
		}
		if (text != "")
		{
			Manager.BroadcastPlay(_blockPos.ToVector3(), text, 0f);
		}
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x00040E94 File Offset: 0x0003F094
	public void PlayWarning(Vector3i _blockPos, EntityTrader _trader)
	{
		string text = this.warningSound;
		if (string.IsNullOrEmpty(text))
		{
			text = ((_trader != null) ? (_trader.NPCInfo.VoiceSet + "_announce_closing") : "");
		}
		if (text != "")
		{
			Manager.BroadcastPlay(_blockPos.ToVector3(), text, 0f);
		}
	}

	// Token: 0x040009BE RID: 2494
	[PublicizedFrom(EAccessModifier.Private)]
	public string openSound;

	// Token: 0x040009BF RID: 2495
	[PublicizedFrom(EAccessModifier.Private)]
	public string closeSound;

	// Token: 0x040009C0 RID: 2496
	[PublicizedFrom(EAccessModifier.Private)]
	public string warningSound;
}
