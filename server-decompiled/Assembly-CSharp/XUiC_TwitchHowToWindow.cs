using System;
using System.Collections.Generic;
using Twitch;
using UnityEngine.Scripting;

// Token: 0x020010C6 RID: 4294
[Preserve]
public class XUiC_TwitchHowToWindow : XUiController
{
	// Token: 0x06008878 RID: 34936 RVA: 0x00344B0C File Offset: 0x00342D0C
	public override void Init()
	{
		base.Init();
		base.GetChildById("leftButton").OnPress += this.Left_OnPress;
		base.GetChildById("rightButton").OnPress += this.Right_OnPress;
		this.lblTipHeader = Localization.Get("TwitchInfo_TipHeader", false, null);
	}

	// Token: 0x06008879 RID: 34937 RVA: 0x00344B69 File Offset: 0x00342D69
	[PublicizedFrom(EAccessModifier.Private)]
	public void Left_OnPress(XUiController _sender, int _mouseButton)
	{
		this.tipIndex--;
		if (this.tipIndex == -1)
		{
			this.tipIndex = this.TipNames.Count - 1;
		}
		base.RefreshBindings();
	}

	// Token: 0x0600887A RID: 34938 RVA: 0x00344B9B File Offset: 0x00342D9B
	[PublicizedFrom(EAccessModifier.Private)]
	public void Right_OnPress(XUiController _sender, int _mouseButton)
	{
		this.tipIndex++;
		if (this.tipIndex == this.TipNames.Count)
		{
			this.tipIndex = 0;
		}
		base.RefreshBindings();
	}

	// Token: 0x0600887B RID: 34939 RVA: 0x00344BCB File Offset: 0x00342DCB
	public override void OnOpen()
	{
		base.OnOpen();
		this.TipNames = TwitchManager.Current.tipTitleList;
		this.TipText = TwitchManager.Current.tipDescriptionList;
		base.RefreshBindings();
	}

	// Token: 0x0600887C RID: 34940 RVA: 0x00344BFC File Offset: 0x00342DFC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "tipheader")
		{
			value = this.lblTipHeader;
			return true;
		}
		if (bindingName == "tiptitle")
		{
			value = ((this.TipNames.Count > 0) ? this.TipNames[this.tipIndex] : "");
			return true;
		}
		if (!(bindingName == "tiptext"))
		{
			return base.GetBindingValueInternal(ref value, bindingName);
		}
		value = ((this.TipText.Count > 0) ? this.TipText[this.tipIndex] : "");
		return true;
	}

	// Token: 0x040065AD RID: 26029
	[PublicizedFrom(EAccessModifier.Private)]
	public int tipIndex;

	// Token: 0x040065AE RID: 26030
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> TipNames = new List<string>();

	// Token: 0x040065AF RID: 26031
	[PublicizedFrom(EAccessModifier.Private)]
	public List<string> TipText = new List<string>();

	// Token: 0x040065B0 RID: 26032
	[PublicizedFrom(EAccessModifier.Private)]
	public string lblTipHeader;
}
