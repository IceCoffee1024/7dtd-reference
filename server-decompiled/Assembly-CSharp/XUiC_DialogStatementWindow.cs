using System;
using UnityEngine.Scripting;

// Token: 0x02000F45 RID: 3909
[Preserve]
public class XUiC_DialogStatementWindow : XUiController
{
	// Token: 0x17000E61 RID: 3681
	// (get) Token: 0x06007A11 RID: 31249 RVA: 0x002E3E6C File Offset: 0x002E206C
	// (set) Token: 0x06007A12 RID: 31250 RVA: 0x002E3E74 File Offset: 0x002E2074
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

	// Token: 0x06007A13 RID: 31251 RVA: 0x002E3E8C File Offset: 0x002E208C
	public override void Init()
	{
		base.Init();
		XUiController xuiController = base.GetChildById("statementLabel");
		if (xuiController != null)
		{
			this.label = (XUiV_Label)xuiController.ViewComponent;
		}
		xuiController = base.GetChildById("backgroundSprite");
		if (xuiController != null)
		{
			this.backgroundSprite = (XUiV_Sprite)xuiController.ViewComponent;
		}
	}

	// Token: 0x06007A14 RID: 31252 RVA: 0x002E3EDF File Offset: 0x002E20DF
	public override void OnClose()
	{
		base.OnClose();
		this.currentDialog = null;
	}

	// Token: 0x06007A15 RID: 31253 RVA: 0x002E3EEE File Offset: 0x002E20EE
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.IsDirty)
		{
			this.IsDirty = false;
		}
	}

	// Token: 0x06007A16 RID: 31254 RVA: 0x002E3F08 File Offset: 0x002E2108
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		if (bindingName == "statement")
		{
			value = ((this.currentDialog != null && this.currentDialog.CurrentStatement != null) ? this.currentDialog.CurrentStatement.Text : "");
			return true;
		}
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x06007A17 RID: 31255 RVA: 0x002E38A5 File Offset: 0x002E1AA5
	public void Refresh()
	{
		base.RefreshBindings();
		this.IsDirty = true;
	}

	// Token: 0x04005A7A RID: 23162
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Label label;

	// Token: 0x04005A7B RID: 23163
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiV_Sprite backgroundSprite;

	// Token: 0x04005A7C RID: 23164
	[PublicizedFrom(EAccessModifier.Private)]
	public Dialog currentDialog;
}
