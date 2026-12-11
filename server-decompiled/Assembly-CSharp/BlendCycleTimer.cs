using System;

// Token: 0x020013DC RID: 5084
public class BlendCycleTimer
{
	// Token: 0x06009FD3 RID: 40915 RVA: 0x003C6853 File Offset: 0x003C4A53
	public BlendCycleTimer(float inTime, float holdTime, float outTime)
	{
		this.m_inTime = inTime;
		this.m_outTime = outTime;
		this.m_holdTime = holdTime;
		this.m_time = 0f;
		this.m_dir = BlendCycleTimer.Dir.Done;
	}

	// Token: 0x06009FD4 RID: 40916 RVA: 0x003C6894 File Offset: 0x003C4A94
	public void Tick(float dt)
	{
		this.m_blendTimer.Tick(dt);
		switch (this.m_dir)
		{
		case BlendCycleTimer.Dir.In:
			this.m_time += dt;
			if (this.m_time >= this.m_inTime)
			{
				this.m_dir = BlendCycleTimer.Dir.Hold;
				this.m_time = 0f;
				return;
			}
			break;
		case BlendCycleTimer.Dir.Hold:
			if (this.m_holdTime != -1f)
			{
				this.m_time += dt;
				if (this.m_time >= this.m_holdTime)
				{
					this.m_dir = BlendCycleTimer.Dir.Out;
					this.m_time = 0f;
					this.m_blendTimer.BlendTo(0f, this.m_outTime);
				}
			}
			break;
		case BlendCycleTimer.Dir.Out:
			this.m_time += dt;
			if (this.m_time >= this.m_outTime)
			{
				this.m_dir = BlendCycleTimer.Dir.Done;
				return;
			}
			break;
		case BlendCycleTimer.Dir.Done:
			break;
		default:
			return;
		}
	}

	// Token: 0x06009FD5 RID: 40917 RVA: 0x003C6972 File Offset: 0x003C4B72
	public void FadeIn()
	{
		this.m_dir = BlendCycleTimer.Dir.In;
		this.m_time = this.Value * this.m_inTime;
		this.m_blendTimer.BlendTo(1f, this.m_inTime);
	}

	// Token: 0x06009FD6 RID: 40918 RVA: 0x003C69A4 File Offset: 0x003C4BA4
	public void FadeOut()
	{
		this.m_dir = BlendCycleTimer.Dir.Out;
		this.m_time = (1f - this.Value) * this.m_outTime;
		this.m_blendTimer.BlendTo(0f, this.m_outTime);
	}

	// Token: 0x06009FD7 RID: 40919 RVA: 0x003C69DC File Offset: 0x003C4BDC
	public void Restart()
	{
		this.m_time = 0f;
		this.m_dir = BlendCycleTimer.Dir.In;
		this.m_blendTimer.BlendTo(0f, 0f);
		this.m_blendTimer.BlendTo(1f, this.m_inTime);
	}

	// Token: 0x1700131B RID: 4891
	// (get) Token: 0x06009FD8 RID: 40920 RVA: 0x003C6A1B File Offset: 0x003C4C1B
	public BlendCycleTimer.Dir Direction
	{
		get
		{
			return this.m_dir;
		}
	}

	// Token: 0x1700131C RID: 4892
	// (get) Token: 0x06009FD9 RID: 40921 RVA: 0x003C6A23 File Offset: 0x003C4C23
	public float Value
	{
		get
		{
			return this.m_blendTimer.Value;
		}
	}

	// Token: 0x04007902 RID: 30978
	[PublicizedFrom(EAccessModifier.Private)]
	public BlendTimer m_blendTimer = new BlendTimer(0f);

	// Token: 0x04007903 RID: 30979
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_inTime;

	// Token: 0x04007904 RID: 30980
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_outTime;

	// Token: 0x04007905 RID: 30981
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_holdTime;

	// Token: 0x04007906 RID: 30982
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_time;

	// Token: 0x04007907 RID: 30983
	[PublicizedFrom(EAccessModifier.Private)]
	public BlendCycleTimer.Dir m_dir;

	// Token: 0x020013DD RID: 5085
	public enum Dir
	{
		// Token: 0x04007909 RID: 30985
		In,
		// Token: 0x0400790A RID: 30986
		Hold,
		// Token: 0x0400790B RID: 30987
		Out,
		// Token: 0x0400790C RID: 30988
		Done
	}
}
