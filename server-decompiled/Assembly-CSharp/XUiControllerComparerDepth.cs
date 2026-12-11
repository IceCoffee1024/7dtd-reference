using System;
using System.Collections.Generic;

// Token: 0x02001147 RID: 4423
public class XUiControllerComparerDepth : IComparer<XUiController>
{
	// Token: 0x06008B8C RID: 35724 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiControllerComparerDepth()
	{
	}

	// Token: 0x06008B8D RID: 35725 RVA: 0x0035443C File Offset: 0x0035263C
	public int Compare(XUiController _x, XUiController _y)
	{
		if (_x == _y)
		{
			return 0;
		}
		if (_y == null)
		{
			return 1;
		}
		if (_x == null)
		{
			return -1;
		}
		return _x.ViewComponent.Depth.CompareTo(_y.ViewComponent.Depth);
	}

	// Token: 0x17001053 RID: 4179
	// (get) Token: 0x06008B8E RID: 35726 RVA: 0x00354477 File Offset: 0x00352677
	public static XUiControllerComparerDepth Instance
	{
		get
		{
			XUiControllerComparerDepth xuiControllerComparerDepth;
			if ((xuiControllerComparerDepth = XUiControllerComparerDepth.instance) == null)
			{
				xuiControllerComparerDepth = (XUiControllerComparerDepth.instance = new XUiControllerComparerDepth());
			}
			return xuiControllerComparerDepth;
		}
	}

	// Token: 0x0400678D RID: 26509
	[PublicizedFrom(EAccessModifier.Private)]
	public static XUiControllerComparerDepth instance;
}
