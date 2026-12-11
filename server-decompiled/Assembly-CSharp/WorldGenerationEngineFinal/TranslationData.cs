using System;

namespace WorldGenerationEngineFinal
{
	// Token: 0x020017A9 RID: 6057
	public struct TranslationData
	{
		// Token: 0x0600BBE1 RID: 48097 RVA: 0x00458268 File Offset: 0x00456468
		public TranslationData(int _x, int _y, float _randomScaleMin = 0.5f, float _randomScaleMax = 1.5f)
		{
			this.x = _x;
			this.y = _y;
			Rand instance = Rand.Instance;
			this.scale = instance.Range(_randomScaleMin, _randomScaleMax);
			this.rotation = instance.Angle();
		}

		// Token: 0x0600BBE2 RID: 48098 RVA: 0x004582A4 File Offset: 0x004564A4
		public TranslationData(int _x, int _y, float _scale, int _rotation)
		{
			this.x = _x;
			this.y = _y;
			this.scale = _scale;
			this.rotation = _rotation;
		}

		// Token: 0x04008C60 RID: 35936
		public int x;

		// Token: 0x04008C61 RID: 35937
		public int y;

		// Token: 0x04008C62 RID: 35938
		public float scale;

		// Token: 0x04008C63 RID: 35939
		public int rotation;
	}
}
