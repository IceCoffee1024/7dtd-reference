using System;
using System.Text;

// Token: 0x02001560 RID: 5472
public class CallbackMetric : IMetric
{
	// Token: 0x1700141C RID: 5148
	// (get) Token: 0x0600AB58 RID: 43864 RVA: 0x00400C5C File Offset: 0x003FEE5C
	// (set) Token: 0x0600AB59 RID: 43865 RVA: 0x00400C64 File Offset: 0x003FEE64
	public string Header { get; set; }

	// Token: 0x0600AB5A RID: 43866 RVA: 0x00400C6D File Offset: 0x003FEE6D
	public void AppendLastValue(StringBuilder builder)
	{
		builder.Append(this.callback());
	}

	// Token: 0x0600AB5B RID: 43867 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x04007F34 RID: 32564
	public CallbackMetric.GetLastValue callback;

	// Token: 0x02001561 RID: 5473
	// (Invoke) Token: 0x0600AB5E RID: 43870
	public delegate string GetLastValue();
}
