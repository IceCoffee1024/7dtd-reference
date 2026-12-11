using System;
using System.Diagnostics;

// Token: 0x02000004 RID: 4
public class MicroStopwatch : Stopwatch
{
	// Token: 0x0600001E RID: 30 RVA: 0x00002A13 File Offset: 0x00000C13
	public MicroStopwatch()
		: this(true)
	{
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002A1C File Offset: 0x00000C1C
	public MicroStopwatch(bool _bStart)
	{
		if (!Stopwatch.IsHighResolution)
		{
			throw new Exception("On this system the high-resolution performance counter is not available");
		}
		if (_bStart)
		{
			base.Start();
		}
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000020 RID: 32 RVA: 0x00002A55 File Offset: 0x00000C55
	public long ElapsedMicroseconds
	{
		get
		{
			return (long)((double)base.ElapsedTicks * this.microSecPerTick);
		}
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002A66 File Offset: 0x00000C66
	public static MicroStopwatch a()
	{
		MicroStopwatch microStopwatch = new MicroStopwatch();
		microStopwatch.Start();
		return microStopwatch;
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00002A73 File Offset: 0x00000C73
	public void ResetAndRestart()
	{
		base.Reset();
		base.Start();
	}

	// Token: 0x0400000C RID: 12
	private readonly double microSecPerTick = 1000000.0 / (double)Stopwatch.Frequency;
}
