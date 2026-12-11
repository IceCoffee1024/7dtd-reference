using System;
using UnityEngine;

// Token: 0x0200117E RID: 4478
public class XUiV_Empty : XUiView
{
	// Token: 0x170010D9 RID: 4313
	// (get) Token: 0x06008DF8 RID: 36344 RVA: 0x0001FF22 File Offset: 0x0001E122
	public override UIRect UiRect
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return null;
		}
	}

	// Token: 0x06008DF9 RID: 36345 RVA: 0x0035DCC1 File Offset: 0x0035BEC1
	public XUiV_Empty(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x170010DA RID: 4314
	// (get) Token: 0x06008DFA RID: 36346 RVA: 0x0035E515 File Offset: 0x0035C715
	public override Vector3[] WorldCorners
	{
		get
		{
			return XUiV_Empty.WorldCornersEmpty;
		}
	}

	// Token: 0x0400688F RID: 26767
	public static readonly Vector3[] WorldCornersEmpty = new Vector3[4];
}
