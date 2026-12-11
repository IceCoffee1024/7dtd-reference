using System;
using UnityEngine.Scripting;

// Token: 0x02000DAF RID: 3503
[Preserve]
public abstract class XUiC_OptionEntryComboAbs : XUiC_OptionEntryAbs
{
	// Token: 0x060069FB RID: 27131 RVA: 0x0029EF34 File Offset: 0x0029D134
	[XuiBindEvent("OnValueChangedGeneric", "comboGeneric")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnComboValueChanged(XUiController _sender)
	{
		if (base.ApplyImmediately)
		{
			this.immediatelyApplyCurrentSelection();
		}
		base.invokeValueChanged();
	}

	// Token: 0x060069FC RID: 27132
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void immediatelyApplyCurrentSelection();

	// Token: 0x060069FD RID: 27133 RVA: 0x0029EF4A File Offset: 0x0029D14A
	[PublicizedFrom(EAccessModifier.Protected)]
	public XUiC_OptionEntryComboAbs()
	{
	}
}
