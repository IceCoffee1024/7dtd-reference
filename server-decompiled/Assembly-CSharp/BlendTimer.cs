using System;
using UnityEngine;

// Token: 0x020013DB RID: 5083
public class BlendTimer
{
	// Token: 0x06009FCC RID: 40908 RVA: 0x003C66B4 File Offset: 0x003C48B4
	public BlendTimer()
		: this(1f)
	{
	}

	// Token: 0x06009FCD RID: 40909 RVA: 0x003C66C4 File Offset: 0x003C48C4
	public BlendTimer(float initialValue)
	{
		this.m_time[0] = (this.m_time[1] = 0f);
		float[] value = this.m_value;
		int num = 0;
		float[] value2 = this.m_value;
		int num2 = 1;
		this.m_value[2] = initialValue;
		value[num] = (value2[num2] = initialValue);
	}

	// Token: 0x06009FCE RID: 40910 RVA: 0x003C6728 File Offset: 0x003C4928
	public void Tick(float dt)
	{
		if (this.m_time[1] != 0f)
		{
			this.m_time[0] += dt;
			if (this.m_time[0] >= this.m_time[1])
			{
				this.m_value[0] = this.m_value[2];
				this.m_time[1] = 0f;
				return;
			}
			this.m_value[0] = Mathf.Lerp(this.m_value[1], this.m_value[2], this.m_time[0] / this.m_time[1]);
		}
	}

	// Token: 0x06009FCF RID: 40911 RVA: 0x003C67B4 File Offset: 0x003C49B4
	public void BlendTo(float value, float time)
	{
		if (time > 0f)
		{
			this.m_value[1] = this.m_value[0];
			this.m_value[2] = value;
			this.m_time[0] = 0f;
			this.m_time[1] = time;
			return;
		}
		float[] value2 = this.m_value;
		int num = 0;
		float[] value3 = this.m_value;
		int num2 = 1;
		this.m_value[2] = value;
		value2[num] = (value3[num2] = value);
		this.m_time[1] = 0f;
	}

	// Token: 0x06009FD0 RID: 40912 RVA: 0x003C6825 File Offset: 0x003C4A25
	public void BlendToRate(float value, float unitsPerSecond)
	{
		this.BlendTo(value, Mathf.Abs(value - this.m_value[0]) / unitsPerSecond);
	}

	// Token: 0x17001319 RID: 4889
	// (get) Token: 0x06009FD1 RID: 40913 RVA: 0x003C683F File Offset: 0x003C4A3F
	public float Value
	{
		get
		{
			return this.m_value[0];
		}
	}

	// Token: 0x1700131A RID: 4890
	// (get) Token: 0x06009FD2 RID: 40914 RVA: 0x003C6849 File Offset: 0x003C4A49
	public float Target
	{
		get
		{
			return this.m_value[2];
		}
	}

	// Token: 0x04007900 RID: 30976
	[PublicizedFrom(EAccessModifier.Private)]
	public float[] m_value = new float[3];

	// Token: 0x04007901 RID: 30977
	[PublicizedFrom(EAccessModifier.Private)]
	public float[] m_time = new float[2];
}
