using System;
using System.Collections.Generic;
using System.Text;
using Unity.Profiling;

// Token: 0x02001564 RID: 5476
public class ProfilingMetricCapture
{
	// Token: 0x0600AB69 RID: 43881 RVA: 0x00400E20 File Offset: 0x003FF020
	public void AddDummy(string header)
	{
		this.metrics.Add(new ConstantValueMetric
		{
			Header = header,
			value = 0
		});
	}

	// Token: 0x0600AB6A RID: 43882 RVA: 0x00400E40 File Offset: 0x003FF040
	public void Add(string header, ProfilerRecorder recorder)
	{
		if (!recorder.IsRunning)
		{
			recorder.Start();
		}
		this.metrics.Add(new ProfilerRecorderMetric
		{
			recorder = recorder,
			Header = header
		});
	}

	// Token: 0x0600AB6B RID: 43883 RVA: 0x00400E70 File Offset: 0x003FF070
	public void Add(string header, CallbackMetric.GetLastValue callback)
	{
		this.metrics.Add(new CallbackMetric
		{
			callback = callback,
			Header = header
		});
	}

	// Token: 0x0600AB6C RID: 43884 RVA: 0x00400E90 File Offset: 0x003FF090
	public void Add(IMetric metric)
	{
		this.metrics.Add(metric);
	}

	// Token: 0x0600AB6D RID: 43885 RVA: 0x00400EA0 File Offset: 0x003FF0A0
	public void Cleanup()
	{
		foreach (IMetric metric in this.metrics)
		{
			metric.Cleanup();
		}
		this.metrics.Clear();
	}

	// Token: 0x0600AB6E RID: 43886 RVA: 0x00400EFC File Offset: 0x003FF0FC
	public string GetCsvHeader()
	{
		for (int i = 0; i < this.metrics.Count; i++)
		{
			this.outputBuilder.Append(this.metrics[i].Header);
			if (i < this.metrics.Count - 1)
			{
				this.outputBuilder.Append(",");
			}
		}
		string text = this.outputBuilder.ToString();
		this.outputBuilder.Clear();
		return text;
	}

	// Token: 0x0600AB6F RID: 43887 RVA: 0x00400F74 File Offset: 0x003FF174
	public string GetLastValueCsv()
	{
		for (int i = 0; i < this.metrics.Count; i++)
		{
			this.metrics[i].AppendLastValue(this.outputBuilder);
			if (i < this.metrics.Count - 1)
			{
				this.outputBuilder.Append(",");
			}
		}
		string text = this.outputBuilder.ToString();
		this.outputBuilder.Clear();
		return text;
	}

	// Token: 0x0600AB70 RID: 43888 RVA: 0x00400FE8 File Offset: 0x003FF1E8
	public string PrettyPrint()
	{
		for (int i = 0; i < this.metrics.Count; i++)
		{
			this.outputBuilder.AppendFormat("{0}: ", this.metrics[i].Header);
			this.metrics[i].AppendLastValue(this.outputBuilder);
			this.outputBuilder.AppendLine();
		}
		string text = this.outputBuilder.ToString();
		this.outputBuilder.Clear();
		return text;
	}

	// Token: 0x04007F3C RID: 32572
	[PublicizedFrom(EAccessModifier.Private)]
	public List<IMetric> metrics = new List<IMetric>();

	// Token: 0x04007F3D RID: 32573
	[PublicizedFrom(EAccessModifier.Private)]
	public StringBuilder outputBuilder = new StringBuilder();
}
