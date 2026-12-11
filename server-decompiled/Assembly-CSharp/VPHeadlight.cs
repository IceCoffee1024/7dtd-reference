using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000CBC RID: 3260
[Preserve]
public class VPHeadlight : VehiclePart
{
	// Token: 0x06006369 RID: 25449 RVA: 0x002751A0 File Offset: 0x002733A0
	public override void InitPrefabConnections()
	{
		this.headlightT = base.GetTransform();
		if (this.headlightT)
		{
			GameObject gameObject = this.headlightT.gameObject;
			this.lights = new List<Light>();
			gameObject.GetComponentsInChildren<Light>(true, this.lights);
			for (int i = this.lights.Count - 1; i >= 0; i--)
			{
				if (this.lights[i].type != LightType.Spot)
				{
					this.lights.RemoveAt(i);
				}
			}
		}
		Transform transform = base.GetTransform("matT");
		if (transform)
		{
			MeshRenderer componentInChildren = transform.GetComponentInChildren<MeshRenderer>();
			if (componentInChildren)
			{
				this.headlightMat = componentInChildren.material;
			}
		}
		this.modT = base.GetTransform("modT");
		if (this.modT)
		{
			List<MeshRenderer> list = new List<MeshRenderer>();
			this.modT.GetComponentsInChildren<MeshRenderer>(list);
			for (int j = 0; j < list.Count; j++)
			{
				MeshRenderer meshRenderer = list[j];
				if (meshRenderer.gameObject.CompareTag("LOD"))
				{
					if (!this.modMat)
					{
						this.modMat = meshRenderer.material;
					}
					else
					{
						meshRenderer.material = this.modMat;
					}
				}
			}
		}
		this.modOnT = base.GetTransform("modOnT");
		if (this.modOnT)
		{
			GameObject gameObject2 = this.modOnT.gameObject;
			this.modLights = new List<Light>();
			gameObject2.GetComponentsInChildren<Light>(true, this.modLights);
			for (int k = this.modLights.Count - 1; k >= 0; k--)
			{
				if (this.modLights[k].type != LightType.Spot)
				{
					this.modLights.RemoveAt(k);
				}
			}
		}
		this.curIntensity = -1f;
	}

	// Token: 0x0600636A RID: 25450 RVA: 0x00275364 File Offset: 0x00273564
	public override void SetProperties(DynamicProperties _properties)
	{
		base.SetProperties(_properties);
		StringParsers.TryParseFloat(base.GetProperty("bright"), out this.bright);
		this.properties.ParseColorHex("matEmissive", ref this.headLightEmissive);
		this.properties.ParseColorHex("modMatEmissive", ref this.modMatEmissive);
		this.properties.ParseColorHex("tailEmissive", ref this.tailLightEmissive);
	}

	// Token: 0x0600636B RID: 25451 RVA: 0x002753D1 File Offset: 0x002735D1
	public override void SetMods()
	{
		base.SetMods();
		this.UpdateOn();
	}

	// Token: 0x0600636C RID: 25452 RVA: 0x002753DF File Offset: 0x002735DF
	public override void HandleEvent(VehiclePart.Event _event, VehiclePart _part, float _arg)
	{
		if (_event == VehiclePart.Event.LightsOn)
		{
			this.SetOn(_arg != 0f);
			this.PlaySound();
		}
	}

	// Token: 0x0600636D RID: 25453 RVA: 0x002753FC File Offset: 0x002735FC
	public override void Update(float _dt)
	{
		if (this.IsBroken())
		{
			this.SetOn(false);
			return;
		}
		if (this.lights != null)
		{
			float num = (this.vehicle.EffectLightIntensity - 1f) * 0.5f + 1f;
			num = Utils.FastClamp(num, 0f, 10f);
			if (num != this.curIntensity)
			{
				this.curIntensity = num;
				float num2 = this.bright * num;
				float num3 = 50f * num;
				if (this.modInstalled && this.modLights != null)
				{
					num2 *= 0.58f;
					for (int i = this.modLights.Count - 1; i >= 0; i--)
					{
						Light light = this.modLights[i];
						light.intensity = num2;
						light.range = num3;
					}
				}
				for (int j = this.lights.Count - 1; j >= 0; j--)
				{
					Light light2 = this.lights[j];
					light2.intensity = num2;
					light2.range = num3;
				}
			}
		}
		this.SetTailLights();
	}

	// Token: 0x0600636E RID: 25454 RVA: 0x002754FC File Offset: 0x002736FC
	public void SetTailLights()
	{
		float num = 0f;
		if (this.isOn)
		{
			num = 0.5f;
		}
		if (this.vehicle.CurrentIsBreak)
		{
			num = 1f;
		}
		if (num == this.tailLightIntensity)
		{
			return;
		}
		this.tailLightIntensity = num;
		if (this.vehicle.mainEmissiveMat && this.tailLightEmissive.a > 0f)
		{
			Color color = this.tailLightEmissive;
			color.r *= num;
			color.g *= num;
			color.b *= num;
			this.vehicle.mainEmissiveMat.SetColor("_EmissionColor", color);
		}
	}

	// Token: 0x0600636F RID: 25455 RVA: 0x002755A6 File Offset: 0x002737A6
	public bool IsOn()
	{
		return this.isOn;
	}

	// Token: 0x06006370 RID: 25456 RVA: 0x002755AE File Offset: 0x002737AE
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetOn(bool _isOn)
	{
		if (_isOn == this.isOn)
		{
			return;
		}
		this.isOn = _isOn;
		this.UpdateOn();
		this.SetTailLights();
	}

	// Token: 0x06006371 RID: 25457 RVA: 0x002755D0 File Offset: 0x002737D0
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateOn()
	{
		this.curIntensity = -1f;
		if (this.headlightT)
		{
			this.headlightT.gameObject.SetActive(this.isOn);
		}
		if (this.headlightMat)
		{
			Color color = (this.isOn ? this.headLightEmissive : Color.black);
			this.headlightMat.SetColor("_EmissionColor", color);
		}
		if (this.modInstalled)
		{
			if (this.modOnT)
			{
				this.modOnT.gameObject.SetActive(this.isOn);
			}
			if (this.modMat)
			{
				Color color2 = (this.isOn ? this.modMatEmissive : Color.black);
				this.modMat.SetColor("_EmissionColor", color2);
			}
		}
	}

	// Token: 0x06006372 RID: 25458 RVA: 0x0027569E File Offset: 0x0027389E
	public float GetLightLevel()
	{
		if (!this.isOn)
		{
			return 0f;
		}
		return this.bright * 3f;
	}

	// Token: 0x06006373 RID: 25459 RVA: 0x002756BC File Offset: 0x002738BC
	[PublicizedFrom(EAccessModifier.Private)]
	public void PlaySound()
	{
		EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
		if (!primaryPlayer || !primaryPlayer.IsSpawned())
		{
			return;
		}
		if (this.vehicle.entity != null && !this.vehicle.entity.isEntityRemote)
		{
			this.vehicle.entity.PlayOneShot("UseActions/flashlight_toggle", false, false, false, null, 1f);
		}
	}

	// Token: 0x04004D87 RID: 19847
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cRange = 50f;

	// Token: 0x04004D88 RID: 19848
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cModBrightPer = 0.58f;

	// Token: 0x04004D89 RID: 19849
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform headlightT;

	// Token: 0x04004D8A RID: 19850
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Light> lights;

	// Token: 0x04004D8B RID: 19851
	[PublicizedFrom(EAccessModifier.Private)]
	public Material headlightMat;

	// Token: 0x04004D8C RID: 19852
	[PublicizedFrom(EAccessModifier.Private)]
	public Color headLightEmissive;

	// Token: 0x04004D8D RID: 19853
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform modT;

	// Token: 0x04004D8E RID: 19854
	[PublicizedFrom(EAccessModifier.Private)]
	public Material modMat;

	// Token: 0x04004D8F RID: 19855
	[PublicizedFrom(EAccessModifier.Private)]
	public Color modMatEmissive;

	// Token: 0x04004D90 RID: 19856
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform modOnT;

	// Token: 0x04004D91 RID: 19857
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Light> modLights;

	// Token: 0x04004D92 RID: 19858
	[PublicizedFrom(EAccessModifier.Private)]
	public float bright;

	// Token: 0x04004D93 RID: 19859
	[PublicizedFrom(EAccessModifier.Private)]
	public Color tailLightEmissive;

	// Token: 0x04004D94 RID: 19860
	[PublicizedFrom(EAccessModifier.Private)]
	public float tailLightIntensity = -1f;

	// Token: 0x04004D95 RID: 19861
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isOn;

	// Token: 0x04004D96 RID: 19862
	[PublicizedFrom(EAccessModifier.Private)]
	public float curIntensity;
}
