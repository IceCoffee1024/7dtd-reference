using System;
using System.Collections.Generic;
using System.Diagnostics;

// Token: 0x02000CEF RID: 3311
public class NetPackageMeasure
{
	// Token: 0x0600650D RID: 25869 RVA: 0x0027CF41 File Offset: 0x0027B141
	public NetPackageMeasure(double _windowSizeSeconds)
	{
		this.timeWindowTicks = (long)(_windowSizeSeconds * (double)Stopwatch.Frequency);
		this.timer.Start();
	}

	// Token: 0x0600650E RID: 25870 RVA: 0x0027CF79 File Offset: 0x0027B179
	public void AddSample(long _totalBytes)
	{
		this.samples.AddLast(new NetPackageMeasure.Sample(this.timer.ElapsedTicks, _totalBytes));
		this.totalSent += _totalBytes;
	}

	// Token: 0x0600650F RID: 25871 RVA: 0x0027CFA8 File Offset: 0x0027B1A8
	public void RecalculateTotals()
	{
		this.timer.Stop();
		while (this.samples.First != null && Math.Abs(this.timer.ElapsedTicks - this.samples.First.Value.timestamp) > this.timeWindowTicks)
		{
			NetPackageMeasure.Sample value = this.samples.First.Value;
			this.totalSent -= value.totalBytesSent;
			this.samples.RemoveFirst();
		}
		this.timer.Start();
	}

	// Token: 0x04004ED8 RID: 20184
	[PublicizedFrom(EAccessModifier.Private)]
	public long timeWindowTicks;

	// Token: 0x04004ED9 RID: 20185
	[PublicizedFrom(EAccessModifier.Private)]
	public LinkedList<NetPackageMeasure.Sample> samples = new LinkedList<NetPackageMeasure.Sample>();

	// Token: 0x04004EDA RID: 20186
	[PublicizedFrom(EAccessModifier.Private)]
	public Stopwatch timer = new Stopwatch();

	// Token: 0x04004EDB RID: 20187
	public long totalSent;

	// Token: 0x02000CF0 RID: 3312
	public struct Sample
	{
		// Token: 0x06006510 RID: 25872 RVA: 0x0027D037 File Offset: 0x0027B237
		public Sample(long _timestamp, long _totalBytesSent)
		{
			this.timestamp = _timestamp;
			this.totalBytesSent = _totalBytesSent;
		}

		// Token: 0x04004EDC RID: 20188
		public long totalBytesSent;

		// Token: 0x04004EDD RID: 20189
		public long timestamp;
	}
}
