using System;
using UnityEngine;

// Token: 0x0200151B RID: 5403
public class AudioGamepadRumbleSource
{
	// Token: 0x0600A91D RID: 43293 RVA: 0x003F0679 File Offset: 0x003EE879
	public AudioGamepadRumbleSource()
	{
		this.samples = new float[64];
	}

	// Token: 0x0600A91E RID: 43294 RVA: 0x003F068E File Offset: 0x003EE88E
	public void SetAudioSource(AudioSource _audioSource, float _strengthMultiplier, bool _locationBased)
	{
		this.audioSrc = _audioSource;
		this.strengthMultiplier = _strengthMultiplier;
		this.locationBased = _locationBased;
		this.timeAdded = Time.time;
	}

	// Token: 0x0600A91F RID: 43295 RVA: 0x003F06B0 File Offset: 0x003EE8B0
	public float GetSample(int channel)
	{
		this.audioSrc.GetOutputData(this.samples, channel);
		float num = 0f;
		for (int i = 0; i < 64; i++)
		{
			num += this.samples[i];
		}
		return num / 64f;
	}

	// Token: 0x0600A920 RID: 43296 RVA: 0x003F06F6 File Offset: 0x003EE8F6
	public void Clear()
	{
		this.audioSrc = null;
	}

	// Token: 0x04007D83 RID: 32131
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cSampleCount = 64;

	// Token: 0x04007D84 RID: 32132
	public AudioSource audioSrc;

	// Token: 0x04007D85 RID: 32133
	public float[] samples;

	// Token: 0x04007D86 RID: 32134
	public float strengthMultiplier;

	// Token: 0x04007D87 RID: 32135
	public bool locationBased;

	// Token: 0x04007D88 RID: 32136
	public float timeAdded;
}
