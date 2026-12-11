using System;
using UnityEngine;

// Token: 0x02001445 RID: 5189
public class GameTimer
{
	// Token: 0x17001346 RID: 4934
	// (get) Token: 0x0600A295 RID: 41621 RVA: 0x003D1A8F File Offset: 0x003CFC8F
	public static GameTimer Instance
	{
		get
		{
			if (GameTimer.m_Instance == null)
			{
				GameTimer.m_Instance = new GameTimer(20f);
			}
			return GameTimer.m_Instance;
		}
	}

	// Token: 0x0600A296 RID: 41622 RVA: 0x003D1AAC File Offset: 0x003CFCAC
	public GameTimer(float _t)
	{
		this.ticksPerSecond = _t;
		this.ms = new MicroStopwatch();
		this.Reset(0UL);
	}

	// Token: 0x0600A297 RID: 41623 RVA: 0x003D1ACE File Offset: 0x003CFCCE
	public void Reset(ulong _ticks = 0UL)
	{
		this.elapsedPartialTicks = 0f;
		this.ticks = _ticks;
		this.ticksSincePlayfieldLoaded = 0UL;
		this.elapsedTicksD = 0.0;
		this.lastMillis = 0L;
		this.ms.ResetAndRestart();
	}

	// Token: 0x0600A298 RID: 41624 RVA: 0x003D1B0C File Offset: 0x003CFD0C
	public void updateTimer(bool _bServerIsStopped)
	{
		if (_bServerIsStopped)
		{
			this.Reset(this.ticks);
			return;
		}
		long elapsedMilliseconds = this.ms.ElapsedMilliseconds;
		long num = elapsedMilliseconds - this.lastMillis;
		this.lastMillis = elapsedMilliseconds;
		this.elapsedTicksD += (double)(Time.timeScale * (float)num) / 1000.0 * (double)this.ticksPerSecond;
		this.elapsedTicks = (int)this.elapsedTicksD;
		this.elapsedPartialTicks = (float)(this.elapsedTicksD - (double)this.elapsedTicks);
		this.elapsedTicksD -= (double)this.elapsedTicks;
		this.ticks += (ulong)((long)this.elapsedTicks);
		this.ticksSincePlayfieldLoaded += (ulong)((long)this.elapsedTicks);
	}

	// Token: 0x04007A50 RID: 31312
	public ulong ticks;

	// Token: 0x04007A51 RID: 31313
	public ulong ticksSincePlayfieldLoaded;

	// Token: 0x04007A52 RID: 31314
	public int elapsedTicks;

	// Token: 0x04007A53 RID: 31315
	public float elapsedPartialTicks;

	// Token: 0x04007A54 RID: 31316
	[PublicizedFrom(EAccessModifier.Private)]
	public double elapsedTicksD;

	// Token: 0x04007A55 RID: 31317
	[PublicizedFrom(EAccessModifier.Private)]
	public float ticksPerSecond;

	// Token: 0x04007A56 RID: 31318
	[PublicizedFrom(EAccessModifier.Private)]
	public long lastMillis;

	// Token: 0x04007A57 RID: 31319
	[PublicizedFrom(EAccessModifier.Private)]
	public static GameTimer m_Instance;

	// Token: 0x04007A58 RID: 31320
	[PublicizedFrom(EAccessModifier.Private)]
	public MicroStopwatch ms;
}
