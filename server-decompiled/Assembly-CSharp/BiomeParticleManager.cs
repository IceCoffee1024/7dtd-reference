using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001360 RID: 4960
public class BiomeParticleManager
{
	// Token: 0x06009C49 RID: 40009 RVA: 0x000027FC File Offset: 0x000009FC
	public static void RegisterEffect(string biomeName, string prefabName, float chunkMargin)
	{
	}

	// Token: 0x06009C4A RID: 40010 RVA: 0x0001FF22 File Offset: 0x0001E122
	public static List<GameObject> SpawnParticles(Chunk chunk, Transform _parent)
	{
		return null;
	}

	// Token: 0x040075A9 RID: 30121
	[PublicizedFrom(EAccessModifier.Private)]
	public static Dictionary<string, DictionaryList<string, BiomeParticleManager.ParticleEffectData>> effects;

	// Token: 0x040075AA RID: 30122
	public static bool RegistrationCompleted;

	// Token: 0x02001361 RID: 4961
	public struct ParticleEffectData
	{
		// Token: 0x040075AB RID: 30123
		public string biomeName;

		// Token: 0x040075AC RID: 30124
		public string prefabName;

		// Token: 0x040075AD RID: 30125
		public float chunkMargin;
	}
}
