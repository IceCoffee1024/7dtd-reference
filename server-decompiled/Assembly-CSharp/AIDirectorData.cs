using System;
using System.Collections.Generic;

// Token: 0x02000415 RID: 1045
public abstract class AIDirectorData
{
	// Token: 0x0600203A RID: 8250 RVA: 0x000C33B2 File Offset: 0x000C15B2
	public static void InitStatic()
	{
		AIDirectorData.noisySounds = new CaseInsensitiveStringDictionary<AIDirectorData.Noise>();
	}

	// Token: 0x0600203B RID: 8251 RVA: 0x000C33BE File Offset: 0x000C15BE
	public static void Cleanup()
	{
		if (AIDirectorData.noisySounds != null)
		{
			AIDirectorData.noisySounds.Clear();
		}
	}

	// Token: 0x0600203C RID: 8252 RVA: 0x000C33D1 File Offset: 0x000C15D1
	public static void AddNoisySound(string _name, AIDirectorData.Noise _noise)
	{
		AIDirectorData.noisySounds.Add(_name, _noise);
	}

	// Token: 0x0600203D RID: 8253 RVA: 0x000C33DF File Offset: 0x000C15DF
	public static bool FindNoise(string name, out AIDirectorData.Noise noise)
	{
		if (name == null)
		{
			noise = default(AIDirectorData.Noise);
			return false;
		}
		return AIDirectorData.noisySounds.TryGetValue(name, out noise);
	}

	// Token: 0x0600203E RID: 8254 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public AIDirectorData()
	{
	}

	// Token: 0x04001613 RID: 5651
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, AIDirectorData.Noise> noisySounds;

	// Token: 0x02000416 RID: 1046
	public struct Noise
	{
		// Token: 0x0600203F RID: 8255 RVA: 0x000C33F9 File Offset: 0x000C15F9
		public Noise(string _source, float _volume, float _duration, float _muffledWhenCrouched, float _heatMapStrength, ulong _heatMapWorldTimeToLive)
		{
			this.volume = _volume;
			this.duration = _duration;
			this.muffledWhenCrouched = _muffledWhenCrouched;
			this.heatMapStrength = _heatMapStrength;
			this.heatMapWorldTimeToLive = _heatMapWorldTimeToLive;
		}

		// Token: 0x04001614 RID: 5652
		public float volume;

		// Token: 0x04001615 RID: 5653
		public float duration;

		// Token: 0x04001616 RID: 5654
		public float muffledWhenCrouched;

		// Token: 0x04001617 RID: 5655
		public float heatMapStrength;

		// Token: 0x04001618 RID: 5656
		public ulong heatMapWorldTimeToLive;
	}
}
