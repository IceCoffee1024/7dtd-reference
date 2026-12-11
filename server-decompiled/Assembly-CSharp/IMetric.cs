using System;
using System.Text;

// Token: 0x0200155D RID: 5469
public interface IMetric
{
	// Token: 0x17001419 RID: 5145
	// (get) Token: 0x0600AB4B RID: 43851
	string Header { get; }

	// Token: 0x0600AB4C RID: 43852
	void AppendLastValue(StringBuilder builder);

	// Token: 0x0600AB4D RID: 43853
	void Cleanup();
}
