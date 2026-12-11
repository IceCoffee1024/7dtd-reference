using System;

// Token: 0x020013F6 RID: 5110
public class CountdownTimer
{
	// Token: 0x1700131D RID: 4893
	// (get) Token: 0x0600A041 RID: 41025 RVA: 0x003C8883 File Offset: 0x003C6A83
	// (set) Token: 0x0600A042 RID: 41026 RVA: 0x000027FC File Offset: 0x000009FC
	public long ElapsedMilliseconds
	{
		get
		{
			return (long)this.Elapsed.TotalMilliseconds;
		}
		[PublicizedFrom(EAccessModifier.Private)]
		set
		{
		}
	}

	// Token: 0x0600A043 RID: 41027 RVA: 0x003C8891 File Offset: 0x003C6A91
	public CountdownTimer(float _seconds, bool _start = true)
	{
		this.ms = (long)((int)(_seconds * 1000f));
		this.IsRunning = _start;
		this.offset = 0L;
		if (this.IsRunning)
		{
			this.ResetAndRestart();
			return;
		}
		this.Reset();
	}

	// Token: 0x0600A044 RID: 41028 RVA: 0x003C88CC File Offset: 0x003C6ACC
	public void SetTimeout(float _seconds)
	{
		this.ms = (long)((int)(_seconds * 1000f));
	}

	// Token: 0x0600A045 RID: 41029 RVA: 0x003C88E0 File Offset: 0x003C6AE0
	public bool HasPassed()
	{
		bool flag = false;
		if (this.IsRunning)
		{
			this.Update();
			flag = ((this.offset == 0L) ? (this.ElapsedMilliseconds > this.ms) : (this.ElapsedMilliseconds + this.offset > this.ms));
			if (flag)
			{
				this.offset = 0L;
			}
		}
		return flag;
	}

	// Token: 0x0600A046 RID: 41030 RVA: 0x003C8937 File Offset: 0x003C6B37
	public void SetPassedIn(float _seconds)
	{
		this.offset = (long)((float)this.ms - _seconds * 1000f) - this.ElapsedMilliseconds;
	}

	// Token: 0x0600A047 RID: 41031 RVA: 0x003C8958 File Offset: 0x003C6B58
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		this.Elapsed = DateTime.Now.Subtract(this.StartTime);
	}

	// Token: 0x0600A048 RID: 41032 RVA: 0x003C897E File Offset: 0x003C6B7E
	public void Reset()
	{
		this.Elapsed = TimeSpan.Zero;
		this.StartTime = DateTime.Now;
		this.IsRunning = false;
	}

	// Token: 0x0600A049 RID: 41033 RVA: 0x003C899D File Offset: 0x003C6B9D
	public void ResetAndRestart()
	{
		this.Reset();
		this.IsRunning = true;
	}

	// Token: 0x0600A04A RID: 41034 RVA: 0x003C89AC File Offset: 0x003C6BAC
	public void Stop()
	{
		this.IsRunning = false;
	}

	// Token: 0x04007959 RID: 31065
	[PublicizedFrom(EAccessModifier.Private)]
	public long ms;

	// Token: 0x0400795A RID: 31066
	[PublicizedFrom(EAccessModifier.Private)]
	public long offset;

	// Token: 0x0400795B RID: 31067
	public TimeSpan Elapsed;

	// Token: 0x0400795C RID: 31068
	public bool IsRunning;

	// Token: 0x0400795D RID: 31069
	[PublicizedFrom(EAccessModifier.Private)]
	public DateTime StartTime;
}
