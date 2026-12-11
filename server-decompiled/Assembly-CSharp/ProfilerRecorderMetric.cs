using System;
using System.Text;
using Unity.Profiling;

// Token: 0x0200155F RID: 5471
public class ProfilerRecorderMetric : IMetric
{
	// Token: 0x1700141B RID: 5147
	// (get) Token: 0x0600AB53 RID: 43859 RVA: 0x00400C30 File Offset: 0x003FEE30
	// (set) Token: 0x0600AB54 RID: 43860 RVA: 0x00400C38 File Offset: 0x003FEE38
	public string Header { get; set; }

	// Token: 0x0600AB55 RID: 43861 RVA: 0x00400C41 File Offset: 0x003FEE41
	public void AppendLastValue(StringBuilder builder)
	{
		ProfilerUtils.AppendLastValue(this.recorder, builder);
	}

	// Token: 0x0600AB56 RID: 43862 RVA: 0x00400C4F File Offset: 0x003FEE4F
	public void Cleanup()
	{
		this.recorder.Dispose();
	}

	// Token: 0x04007F32 RID: 32562
	public ProfilerRecorder recorder;
}
