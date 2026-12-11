using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B19 RID: 2841
public class BiomeAtmosphereEffects
{
	// Token: 0x06005412 RID: 21522 RVA: 0x00205A18 File Offset: 0x00203C18
	public void Init(World _world)
	{
		this.world = _world;
		this.worldColorSpectrums = new AtmosphereEffect[255];
		this.worldColorSpectrums[0] = AtmosphereEffect.Load("default", null);
		foreach (KeyValuePair<uint, BiomeDefinition> keyValuePair in _world.Biomes.GetBiomeMap())
		{
			this.worldColorSpectrums[(int)keyValuePair.Value.m_Id] = AtmosphereEffect.Load(keyValuePair.Value.m_SpectrumName, this.worldColorSpectrums[0]);
		}
		this.ForceDefault = false;
	}

	// Token: 0x06005413 RID: 21523 RVA: 0x00205AC8 File Offset: 0x00203CC8
	public void Reload()
	{
		this.Init(this.world);
		this.Update();
	}

	// Token: 0x06005414 RID: 21524 RVA: 0x00205ADC File Offset: 0x00203CDC
	public virtual void Update()
	{
		EntityPlayerLocal primaryPlayer = this.world.GetPrimaryPlayer();
		if (primaryPlayer == null)
		{
			return;
		}
		if (this.ForceDefault)
		{
			this.currentBiomeIntensity = BiomeIntensity.Default;
			return;
		}
		Vector3i blockPosition = primaryPlayer.GetBlockPosition();
		BiomeIntensity biomeIntensity;
		if (!blockPosition.Equals(this.playerPosition) && this.world.GetBiomeIntensity(blockPosition, out biomeIntensity))
		{
			this.playerPosition = blockPosition;
			if (!this.currentBiomeIntensity.Equals(biomeIntensity))
			{
				WorldBiomes biomes = GameManager.Instance.World.Biomes;
				BiomeDefinition biomeDefinition = biomes.GetBiome(biomeIntensity.biomeId0);
				if (biomeDefinition != null)
				{
					biomeDefinition.currentPlayerIntensity = biomeIntensity.intensity0;
				}
				this.nearBiomes[0] = biomeDefinition;
				biomeDefinition = biomes.GetBiome(biomeIntensity.biomeId1);
				if (biomeDefinition != null)
				{
					biomeDefinition.currentPlayerIntensity = biomeIntensity.intensity1;
				}
				this.nearBiomes[1] = biomeDefinition;
				biomeDefinition = biomes.GetBiome(biomeIntensity.biomeId2);
				if (biomeDefinition != null)
				{
					biomeDefinition.currentPlayerIntensity = biomeIntensity.intensity1;
				}
				this.nearBiomes[2] = biomeDefinition;
				biomeDefinition = biomes.GetBiome(biomeIntensity.biomeId3);
				if (biomeDefinition != null)
				{
					biomeDefinition.currentPlayerIntensity = biomeIntensity.intensity2;
				}
				this.nearBiomes[3] = biomeDefinition;
			}
			this.currentBiomeIntensity = biomeIntensity;
		}
	}

	// Token: 0x06005415 RID: 21525 RVA: 0x00205C07 File Offset: 0x00203E07
	public virtual Color GetSkyColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.Sky);
	}

	// Token: 0x06005416 RID: 21526 RVA: 0x00205C17 File Offset: 0x00203E17
	public virtual Color GetAmbientColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.Ambient);
	}

	// Token: 0x06005417 RID: 21527 RVA: 0x00205C27 File Offset: 0x00203E27
	public virtual Color GetSunColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.Sun);
	}

	// Token: 0x06005418 RID: 21528 RVA: 0x00205C37 File Offset: 0x00203E37
	public virtual Color GetMoonColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.Moon);
	}

	// Token: 0x06005419 RID: 21529 RVA: 0x00205C47 File Offset: 0x00203E47
	public virtual Color GetFogColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.Fog);
	}

	// Token: 0x0600541A RID: 21530 RVA: 0x00205C57 File Offset: 0x00203E57
	public virtual Color GetFogFadeColorSpectrum(float _v)
	{
		return this.getColorFromSpectrum(this.currentBiomeIntensity, _v, AtmosphereEffect.ESpecIdx.FogFade);
	}

	// Token: 0x0600541B RID: 21531 RVA: 0x000BDC8F File Offset: 0x000BBE8F
	public virtual Color GetCloudsColor(float _v)
	{
		return Color.white;
	}

	// Token: 0x0600541C RID: 21532 RVA: 0x00205C68 File Offset: 0x00203E68
	[PublicizedFrom(EAccessModifier.Private)]
	public Color getColorFromSpectrum(BiomeIntensity _bi, float _v, AtmosphereEffect.ESpecIdx _spectrumIdx)
	{
		float intensity = _bi.intensity0;
		float intensity2 = _bi.intensity1;
		float intensity3 = _bi.intensity2;
		float num = _bi.intensity3;
		num = 0f;
		return (this.worldColorSpectrums[(int)_bi.biomeId0].spectrums[(int)_spectrumIdx].GetValue(_v) * intensity + this.worldColorSpectrums[(int)_bi.biomeId1].spectrums[(int)_spectrumIdx].GetValue(_v) * intensity2 + this.worldColorSpectrums[(int)_bi.biomeId2].spectrums[(int)_spectrumIdx].GetValue(_v) * intensity3 + this.worldColorSpectrums[(int)_bi.biomeId3].spectrums[(int)_spectrumIdx].GetValue(_v) * num) / (intensity + intensity2 + intensity3 + num);
	}

	// Token: 0x040041EC RID: 16876
	public BiomeDefinition[] nearBiomes = new BiomeDefinition[4];

	// Token: 0x040041ED RID: 16877
	[PublicizedFrom(EAccessModifier.Private)]
	public BiomeIntensity currentBiomeIntensity = BiomeIntensity.Default;

	// Token: 0x040041EE RID: 16878
	[PublicizedFrom(EAccessModifier.Private)]
	public World world;

	// Token: 0x040041EF RID: 16879
	[PublicizedFrom(EAccessModifier.Private)]
	public AtmosphereEffect[] worldColorSpectrums;

	// Token: 0x040041F0 RID: 16880
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i playerPosition;

	// Token: 0x040041F1 RID: 16881
	public bool ForceDefault;
}
