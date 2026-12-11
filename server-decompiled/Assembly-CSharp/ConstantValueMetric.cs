using System;
using System.Text;

// Token: 0x0200155E RID: 5470
public class ConstantValueMetric : IMetric
{
	// Token: 0x1700141A RID: 5146
	// (get) Token: 0x0600AB4E RID: 43854 RVA: 0x00400C10 File Offset: 0x003FEE10
	// (set) Token: 0x0600AB4F RID: 43855 RVA: 0x00400C18 File Offset: 0x003FEE18
	public string Header { get; set; }

	// Token: 0x0600AB50 RID: 43856 RVA: 0x00400C21 File Offset: 0x003FEE21
	public void AppendLastValue(StringBuilder builder)
	{
		builder.Append(this.value);
	}

	// Token: 0x0600AB51 RID: 43857 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x04007F31 RID: 32561
	public int value;
}
