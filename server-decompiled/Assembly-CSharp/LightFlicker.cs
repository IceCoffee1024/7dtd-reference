using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200145F RID: 5215
public class LightFlicker : MonoBehaviour
{
	// Token: 0x0600A360 RID: 41824 RVA: 0x003D5AAD File Offset: 0x003D3CAD
	public void Start()
	{
		this.Init();
	}

	// Token: 0x0600A361 RID: 41825 RVA: 0x003D5AB8 File Offset: 0x003D3CB8
	public void Update()
	{
		this.m_time += Time.deltaTime;
		LightFlicker.Interval interval;
		for (;;)
		{
			interval = this.m_steps[this.m_intervalIdx];
			if (this.m_time < interval.Time)
			{
				break;
			}
			this.m_time -= interval.Time;
			this.m_baseLight = interval.Value;
			this.m_intervalIdx++;
			if (this.m_intervalIdx >= this.m_steps.Count)
			{
				this.m_intervalIdx = 0;
			}
		}
		base.GetComponent<Light>().intensity = Mathf.Lerp(this.m_baseLight, interval.Value, this.m_time / interval.Time);
	}

	// Token: 0x0600A362 RID: 41826 RVA: 0x003D5B6B File Offset: 0x003D3D6B
	public void Reset()
	{
		this.MinLight = 0.1f;
		this.MaxLight = 0.5f;
	}

	// Token: 0x0600A363 RID: 41827 RVA: 0x003D5B84 File Offset: 0x003D3D84
	[PublicizedFrom(EAccessModifier.Private)]
	public void Init()
	{
		this.m_intervalIdx = 0;
		this.m_time = 0f;
		this.m_steps = new List<LightFlicker.Interval>();
		this.m_baseLight = this.MinLight;
		base.GetComponent<Light>().intensity = this.m_baseLight;
		float num = 0f;
		do
		{
			LightFlicker.Interval interval = new LightFlicker.Interval();
			interval.Time = global::UnityEngine.Random.Range(Mathf.Max(0.001f, this.IntervalMin), Mathf.Max(0.001f, this.IntervalMax));
			interval.Value = global::UnityEngine.Random.Range(this.MinLight, this.MaxLight);
			this.m_steps.Add(interval);
			num += interval.Time;
		}
		while (num < 5f);
	}

	// Token: 0x04007ABC RID: 31420
	public float MinLight;

	// Token: 0x04007ABD RID: 31421
	public float MaxLight;

	// Token: 0x04007ABE RID: 31422
	public float IntervalMin;

	// Token: 0x04007ABF RID: 31423
	public float IntervalMax;

	// Token: 0x04007AC0 RID: 31424
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public int m_intervalIdx;

	// Token: 0x04007AC1 RID: 31425
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float m_time;

	// Token: 0x04007AC2 RID: 31426
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float m_baseLight;

	// Token: 0x04007AC3 RID: 31427
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<LightFlicker.Interval> m_steps;

	// Token: 0x02001460 RID: 5216
	[PublicizedFrom(EAccessModifier.Private)]
	public class Interval
	{
		// Token: 0x04007AC4 RID: 31428
		public float Time;

		// Token: 0x04007AC5 RID: 31429
		public float Value;
	}
}
