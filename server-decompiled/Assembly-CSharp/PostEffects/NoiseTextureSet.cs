using System;
using UnityEngine;

namespace PostEffects
{
	// Token: 0x02001DEC RID: 7660
	public sealed class NoiseTextureSet : ScriptableObject
	{
		// Token: 0x0600E1E1 RID: 57825 RVA: 0x00507836 File Offset: 0x00505A36
		public Texture2D GetTexture()
		{
			return this.GetTexture(Time.frameCount);
		}

		// Token: 0x0600E1E2 RID: 57826 RVA: 0x00507843 File Offset: 0x00505A43
		public Texture2D GetTexture(int frameCount)
		{
			return this._textures[frameCount % this._textures.Length];
		}

		// Token: 0x0400AB34 RID: 43828
		[SerializeField]
		[PublicizedFrom(EAccessModifier.Private)]
		public Texture2D[] _textures;
	}
}
