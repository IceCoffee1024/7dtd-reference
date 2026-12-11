using System;

// Token: 0x02000B17 RID: 2839
public class AtmosphereEffect
{
	// Token: 0x06005410 RID: 21520 RVA: 0x00205910 File Offset: 0x00203B10
	public static AtmosphereEffect Load(string _folder, AtmosphereEffect _default)
	{
		AtmosphereEffect atmosphereEffect = new AtmosphereEffect();
		string text = "@:Textures/Environment/Spectrums/" + ((_folder != null) ? (_folder + "/") : "");
		atmosphereEffect.spectrums[0] = ColorSpectrum.FromTexture(text + "sky.tga");
		atmosphereEffect.spectrums[1] = ColorSpectrum.FromTexture(text + "ambient.tga");
		atmosphereEffect.spectrums[2] = ColorSpectrum.FromTexture(text + "sun.tga");
		atmosphereEffect.spectrums[3] = ColorSpectrum.FromTexture(text + "moon.tga");
		atmosphereEffect.spectrums[4] = ColorSpectrum.FromTexture(text + "fog.tga");
		atmosphereEffect.spectrums[5] = ColorSpectrum.FromTexture(text + "fogfade.tga");
		if (_default != null)
		{
			for (int i = 0; i < atmosphereEffect.spectrums.Length; i++)
			{
				if (atmosphereEffect.spectrums[i] == null)
				{
					atmosphereEffect.spectrums[i] = _default.spectrums[i];
				}
			}
		}
		return atmosphereEffect;
	}

	// Token: 0x040041E3 RID: 16867
	public ColorSpectrum[] spectrums = new ColorSpectrum[6];

	// Token: 0x02000B18 RID: 2840
	public enum ESpecIdx
	{
		// Token: 0x040041E5 RID: 16869
		Sky,
		// Token: 0x040041E6 RID: 16870
		Ambient,
		// Token: 0x040041E7 RID: 16871
		Sun,
		// Token: 0x040041E8 RID: 16872
		Moon,
		// Token: 0x040041E9 RID: 16873
		Fog,
		// Token: 0x040041EA RID: 16874
		FogFade,
		// Token: 0x040041EB RID: 16875
		Count
	}
}
