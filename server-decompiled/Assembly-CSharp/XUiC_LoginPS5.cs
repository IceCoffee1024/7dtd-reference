using System;
using UnityEngine.Scripting;

// Token: 0x02000061 RID: 97
[Preserve]
public class XUiC_LoginPS5 : XUiC_LoginBase
{
	// Token: 0x17000028 RID: 40
	// (get) Token: 0x060001DE RID: 478 RVA: 0x00010C34 File Offset: 0x0000EE34
	public override string MsgTitleKey
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return "xuiPSNLogin";
		}
	}
}
