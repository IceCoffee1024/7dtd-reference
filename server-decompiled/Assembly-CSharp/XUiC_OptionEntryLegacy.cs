using System;
using UnityEngine.Scripting;

// Token: 0x02000DB8 RID: 3512
[Preserve]
public class XUiC_OptionEntryLegacy : XUiC_OptionEntryAbs
{
	// Token: 0x17000B90 RID: 2960
	// (get) Token: 0x06006A66 RID: 27238 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsChanged
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000B91 RID: 2961
	// (get) Token: 0x06006A67 RID: 27239 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsDefault
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06006A68 RID: 27240 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void initCurrentValue()
	{
	}

	// Token: 0x06006A69 RID: 27241 RVA: 0x000027FC File Offset: 0x000009FC
	public override void DiscardCurrentChange()
	{
	}

	// Token: 0x06006A6A RID: 27242 RVA: 0x000027FC File Offset: 0x000009FC
	public override void ApplySelection()
	{
	}

	// Token: 0x06006A6B RID: 27243 RVA: 0x000027FC File Offset: 0x000009FC
	public override void ResetToDefault()
	{
	}
}
