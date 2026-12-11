using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000E67 RID: 3687
[Preserve]
public class XUiC_UiLimitsWindow : XUiController
{
	// Token: 0x060070D8 RID: 28888 RVA: 0x00293A3B File Offset: 0x00291C3B
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
	}

	// Token: 0x060070D9 RID: 28889 RVA: 0x002BAF28 File Offset: 0x002B9128
	public override void OnOpen()
	{
		base.OnOpen();
		int manualHeight = global::UnityEngine.Object.FindAnyObjectByType<UIRoot>().manualHeight;
		float scale = this.xui.GetScale();
		this.availableXuiHeight = (float)manualHeight / scale;
		base.RefreshBindings();
	}

	// Token: 0x17000CD9 RID: 3289
	// (get) Token: 0x060070DA RID: 28890 RVA: 0x002BAF62 File Offset: 0x002B9162
	[XuiXmlBinding("height")]
	public int Height
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return Mathf.FloorToInt(this.availableXuiHeight);
		}
	}

	// Token: 0x17000CDA RID: 3290
	// (get) Token: 0x060070DB RID: 28891 RVA: 0x002BAF6F File Offset: 0x002B916F
	[XuiXmlBinding("width_5_4")]
	public int Width5x4
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.calcArWidth(5, 4);
		}
	}

	// Token: 0x17000CDB RID: 3291
	// (get) Token: 0x060070DC RID: 28892 RVA: 0x002BAF79 File Offset: 0x002B9179
	[XuiXmlBinding("width_4_3")]
	public int Width4x3
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.calcArWidth(4, 3);
		}
	}

	// Token: 0x17000CDC RID: 3292
	// (get) Token: 0x060070DD RID: 28893 RVA: 0x002BAF83 File Offset: 0x002B9183
	[XuiXmlBinding("width_3_2")]
	public int Width3x2
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.calcArWidth(3, 2);
		}
	}

	// Token: 0x17000CDD RID: 3293
	// (get) Token: 0x060070DE RID: 28894 RVA: 0x002BAF8D File Offset: 0x002B918D
	[XuiXmlBinding("width_16_10")]
	public int Width16x10
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.calcArWidth(16, 10);
		}
	}

	// Token: 0x17000CDE RID: 3294
	// (get) Token: 0x060070DF RID: 28895 RVA: 0x002BAF99 File Offset: 0x002B9199
	[XuiXmlBinding("width_16_9")]
	public int Width16x9
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			return this.calcArWidth(16, 9);
		}
	}

	// Token: 0x060070E0 RID: 28896 RVA: 0x002BAFA8 File Offset: 0x002B91A8
	[PublicizedFrom(EAccessModifier.Private)]
	public int calcArWidth(int _ratioWidth, int _ratioHeight)
	{
		double uiSizeLimit = GameOptionsManager.GetUiSizeLimit((double)_ratioWidth / (double)_ratioHeight);
		int num = Mathf.RoundToInt((float)((double)(this.availableXuiHeight / (float)_ratioHeight * (float)_ratioWidth) / uiSizeLimit));
		if (num % 2 > 0)
		{
			num--;
		}
		return num;
	}

	// Token: 0x0400557C RID: 21884
	[PublicizedFrom(EAccessModifier.Private)]
	public float availableXuiHeight = 1f;
}
