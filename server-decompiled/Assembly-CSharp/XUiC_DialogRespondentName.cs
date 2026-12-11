using System;
using UnityEngine.Scripting;

// Token: 0x02000F42 RID: 3906
[Preserve]
public class XUiC_DialogRespondentName : XUiController
{
	// Token: 0x17000E5E RID: 3678
	// (get) Token: 0x060079F9 RID: 31225 RVA: 0x002E3815 File Offset: 0x002E1A15
	// (set) Token: 0x060079FA RID: 31226 RVA: 0x002E381D File Offset: 0x002E1A1D
	public Dialog CurrentDialog
	{
		get
		{
			return this.currentDialog;
		}
		set
		{
			this.currentDialog = value;
			base.RefreshBindings();
			this.IsDirty = true;
		}
	}

	// Token: 0x060079FB RID: 31227 RVA: 0x002E3833 File Offset: 0x002E1A33
	public override void OnClose()
	{
		base.OnClose();
		this.currentDialog = null;
	}

	// Token: 0x060079FC RID: 31228 RVA: 0x002E3844 File Offset: 0x002E1A44
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "respondentname")
		{
			value = ((this.xui.Dialog.Respondent != null) ? Localization.Get(this.xui.Dialog.Respondent.EntityName, false, null) : "");
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x060079FD RID: 31229 RVA: 0x002E38A5 File Offset: 0x002E1AA5
	public void Refresh()
	{
		base.RefreshBindings();
		this.IsDirty = true;
	}

	// Token: 0x04005A69 RID: 23145
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label label;

	// Token: 0x04005A6A RID: 23146
	[PublicizedFrom(EAccessModifier.Private)]
	public Dialog currentDialog;
}
