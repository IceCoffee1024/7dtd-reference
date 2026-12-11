using System;

// Token: 0x02001454 RID: 5204
public struct HsvColor
{
	// Token: 0x1700134D RID: 4941
	// (get) Token: 0x0600A30A RID: 41738 RVA: 0x003D4E24 File Offset: 0x003D3024
	// (set) Token: 0x0600A30B RID: 41739 RVA: 0x003D4E33 File Offset: 0x003D3033
	public float normalizedH
	{
		get
		{
			return (float)this.H / 360f;
		}
		set
		{
			this.H = (double)value * 360.0;
		}
	}

	// Token: 0x1700134E RID: 4942
	// (get) Token: 0x0600A30C RID: 41740 RVA: 0x003D4E47 File Offset: 0x003D3047
	// (set) Token: 0x0600A30D RID: 41741 RVA: 0x003D4E50 File Offset: 0x003D3050
	public float normalizedS
	{
		get
		{
			return (float)this.S;
		}
		set
		{
			this.S = (double)value;
		}
	}

	// Token: 0x1700134F RID: 4943
	// (get) Token: 0x0600A30E RID: 41742 RVA: 0x003D4E5A File Offset: 0x003D305A
	// (set) Token: 0x0600A30F RID: 41743 RVA: 0x003D4E63 File Offset: 0x003D3063
	public float normalizedV
	{
		get
		{
			return (float)this.V;
		}
		set
		{
			this.V = (double)value;
		}
	}

	// Token: 0x0600A310 RID: 41744 RVA: 0x003D4E6D File Offset: 0x003D306D
	public HsvColor(double h, double s, double v)
	{
		this.H = h;
		this.S = s;
		this.V = v;
	}

	// Token: 0x0600A311 RID: 41745 RVA: 0x003D4E84 File Offset: 0x003D3084
	public override string ToString()
	{
		return string.Concat(new string[]
		{
			"{",
			this.H.ToCultureInvariantString("f2"),
			",",
			this.S.ToCultureInvariantString("f2"),
			",",
			this.V.ToCultureInvariantString("f2"),
			"}"
		});
	}

	// Token: 0x04007A8C RID: 31372
	public double H;

	// Token: 0x04007A8D RID: 31373
	public double S;

	// Token: 0x04007A8E RID: 31374
	public double V;
}
