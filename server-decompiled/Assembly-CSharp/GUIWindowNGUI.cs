using System;

// Token: 0x02001253 RID: 4691
public class GUIWindowNGUI : GUIWindow
{
	// Token: 0x06009578 RID: 38264 RVA: 0x00389E93 File Offset: 0x00388093
	public GUIWindowNGUI(EnumNGUIWindow _nguiEnum)
		: base(_nguiEnum.ToStringCached<EnumNGUIWindow>())
	{
		this.nguiEnum = _nguiEnum;
	}

	// Token: 0x06009579 RID: 38265 RVA: 0x00389EA8 File Offset: 0x003880A8
	public override void OnOpen()
	{
		this.playerUI.nguiWindowManager.Show(this.nguiEnum, true);
	}

	// Token: 0x0600957A RID: 38266 RVA: 0x00389EC1 File Offset: 0x003880C1
	public override void OnClose()
	{
		base.OnClose();
		this.playerUI.nguiWindowManager.Show(this.nguiEnum, false);
	}

	// Token: 0x04006FF4 RID: 28660
	[PublicizedFrom(EAccessModifier.Protected)]
	public EnumNGUIWindow nguiEnum;
}
