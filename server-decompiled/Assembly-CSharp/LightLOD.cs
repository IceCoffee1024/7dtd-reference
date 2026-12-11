using System;
using Audio;
using UnityEngine;

// Token: 0x0200127E RID: 4734
public class LightLOD : MonoBehaviour
{
	// Token: 0x06009637 RID: 38455 RVA: 0x0038CEA8 File Offset: 0x0038B0A8
	public Light GetLight()
	{
		if (!this.myLight)
		{
			if (!this.otherLight)
			{
				this.myLight = base.GetComponent<Light>();
			}
			else
			{
				this.myLight = this.otherLight;
			}
			if (this.myLight)
			{
				this.shadowStateMaster = this.myLight.shadows;
				this.shadowStrengthMaster = this.myLight.shadowStrength;
			}
		}
		return this.myLight;
	}

	// Token: 0x06009638 RID: 38456 RVA: 0x0038CF1E File Offset: 0x0038B11E
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.Init();
	}

	// Token: 0x06009639 RID: 38457 RVA: 0x0038CF28 File Offset: 0x0038B128
	[PublicizedFrom(EAccessModifier.Private)]
	public void Init()
	{
		if (this.hasInitialized)
		{
			return;
		}
		this.hasInitialized = true;
		this.selfT = base.transform;
		Light light = this.GetLight();
		if (light)
		{
			if (GameManager.IsDedicatedServer && this.registeredRange == 0f)
			{
				this.SetRange(light.range);
			}
			this.lightIntensityMaster = light.intensity;
			this.lightRangeMaster = light.range;
			this.CalcViewDistance();
			if (this.lightStateType != LightStateType.Static)
			{
				Type type = Type.GetType(this.lightStateType.ToStringCached<LightStateType>());
				this.lightState = base.gameObject.GetComponent(type) as LightState;
				if (!this.lightState)
				{
					this.lightState = (LightState)base.gameObject.AddComponent(type);
				}
			}
		}
		if (this.RefFlare)
		{
			this.lensFlare = this.RefFlare.GetComponent<LensFlare>();
		}
		else
		{
			this.lensFlare = base.GetComponent<LensFlare>();
		}
		if (this.RefIlluminatedMaterials != null)
		{
			this.maxLightPowerValues = new float[this.RefIlluminatedMaterials.Length];
			this.cachedMaterials = new Material[this.RefIlluminatedMaterials.Length][];
			for (int i = 0; i < this.RefIlluminatedMaterials.Length; i++)
			{
				Transform transform = this.RefIlluminatedMaterials[i];
				if (transform)
				{
					Renderer component = transform.GetComponent<Renderer>();
					if (component != null)
					{
						Material material = component.material;
						if (material != null)
						{
							if (material.HasProperty("_LightPower"))
							{
								this.maxLightPowerValues[i] = Utils.FastMax(material.GetFloat("_LightPower"), 1f);
							}
							else
							{
								this.maxLightPowerValues[i] = 1f;
							}
						}
						this.cachedMaterials[i] = component.materials;
					}
				}
			}
		}
		if (this.lightStateStart != LightStateType.Static)
		{
			this.LightStateType = this.lightStateStart;
		}
		if (!GameManager.IsDedicatedServer)
		{
			this.audioPlayer = base.GetComponent<AudioPlayer>();
		}
	}

	// Token: 0x0600963A RID: 38458 RVA: 0x0038D114 File Offset: 0x0038B314
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		this.Init();
		if (GameManager.Instance.World == null)
		{
			return;
		}
		this.lightRange = this.lightRangeMaster;
		this.lightIntensity = this.lightIntensityMaster;
		if (this.myLight)
		{
			this.myLight.enabled = false;
		}
		this.isInitialBlockDone = false;
		this.parentT = this.selfT.parent;
		LightManager.LightChanged(this.selfT.position + Origin.position);
		if (GameLightManager.Instance != null)
		{
			GameLightManager.Instance.AddLight(this);
		}
	}

	// Token: 0x0600963B RID: 38459 RVA: 0x0038D1AC File Offset: 0x0038B3AC
	[PublicizedFrom(EAccessModifier.Private)]
	public void CheckInitialBlock()
	{
		if (this.isInitialBlockDone || !this.parentT || !this.selfT)
		{
			return;
		}
		if (this.bed == null)
		{
			this.isInitialBlockDone = true;
			if (!this.isHeld && this.registeredRange == 0f && this.myLight)
			{
				this.SetRange(this.lightRange);
			}
			return;
		}
		World world = GameManager.Instance.World;
		BlockValue blockValue = world.GetBlock(this.bed.pos);
		Block block = blockValue.Block;
		if (block.isMultiBlock && blockValue.ischild)
		{
			Vector3i parentPos = block.multiBlockPos.GetParentPos(this.bed.pos, blockValue);
			blockValue = world.GetBlock(parentPos);
		}
		if (this.bToggleable)
		{
			this.SwitchOnOff((blockValue.meta & 2) > 0, false);
		}
		if (this.registeredRange == 0f && SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && this.myLight)
		{
			this.SetRange(this.lightRange);
		}
		this.isInitialBlockDone = true;
	}

	// Token: 0x1700120C RID: 4620
	// (get) Token: 0x0600963C RID: 38460 RVA: 0x0038D2C4 File Offset: 0x0038B4C4
	// (set) Token: 0x0600963D RID: 38461 RVA: 0x0038D2CC File Offset: 0x0038B4CC
	public LightStateType LightStateType
	{
		get
		{
			return this.lightStateType;
		}
		set
		{
			if (this.lightStateType == value)
			{
				return;
			}
			if (GameManager.IsDedicatedServer)
			{
				return;
			}
			if (this.lightState)
			{
				global::UnityEngine.Object.Destroy(this.lightState);
			}
			this.lightStateType = value;
			if (this.lightStateType != LightStateType.Static)
			{
				Type type = Type.GetType(this.lightStateType.ToStringCached<LightStateType>());
				this.lightState = (LightState)base.gameObject.AddComponent(type);
			}
		}
	}

	// Token: 0x1700120D RID: 4621
	// (get) Token: 0x0600963F RID: 38463 RVA: 0x0038D35A File Offset: 0x0038B55A
	// (set) Token: 0x0600963E RID: 38462 RVA: 0x0038D33A File Offset: 0x0038B53A
	public float MaxIntensity
	{
		get
		{
			return this.lightIntensity;
		}
		set
		{
			this.lightIntensity = value;
			this.lightIntensityMaster = value;
			LightLOD.MaxIntensityEvent maxIntensityChanged = this.MaxIntensityChanged;
			if (maxIntensityChanged == null)
			{
				return;
			}
			maxIntensityChanged();
		}
	}

	// Token: 0x1700120E RID: 4622
	// (set) Token: 0x06009640 RID: 38464 RVA: 0x0038D362 File Offset: 0x0038B562
	public float LightAngle
	{
		set
		{
			if (this.myLight.type == LightType.Spot)
			{
				if (value > 160f)
				{
					value = 160f;
				}
				this.myLight.spotAngle = value;
			}
		}
	}

	// Token: 0x06009641 RID: 38465 RVA: 0x0038D38C File Offset: 0x0038B58C
	public void SetEmissiveColor(bool _on)
	{
		this.SetEmissiveColor(_on ? 1f : 0f);
	}

	// Token: 0x06009642 RID: 38466 RVA: 0x0038D3A4 File Offset: 0x0038B5A4
	public void SetEmissiveColor(float _newV)
	{
		if (_newV <= 0f)
		{
			this.SetEmissiveColor(LightLOD.EmissiveColorOff);
			return;
		}
		Color color;
		if (!this.EmissiveFromLightColorOn)
		{
			color = this.EmissiveColor;
		}
		else
		{
			Light light = this.GetLight();
			if (!light)
			{
				return;
			}
			color = light.color;
		}
		if (_newV >= 1f)
		{
			this.SetEmissiveColor(color);
		}
		float num;
		float num2;
		float num3;
		Color.RGBToHSV(color, out num, out num2, out num3);
		Color color2 = Color.HSVToRGB(num, num2, _newV);
		this.SetEmissiveColor(color2);
	}

	// Token: 0x06009643 RID: 38467 RVA: 0x0038D41C File Offset: 0x0038B61C
	public void SetEmissiveColor(Color _color)
	{
		if (this.RefIlluminatedMaterials == null)
		{
			return;
		}
		if (this.lastEmissiveColor != null && _color == this.lastEmissiveColor.Value)
		{
			return;
		}
		this.lastEmissiveColor = new Color?(_color);
		bool flag = _color != LightLOD.EmissiveColorOff;
		for (int i = 0; i < this.cachedMaterials.Length; i++)
		{
			Material[] array = this.cachedMaterials[i];
			if (array != null)
			{
				foreach (Material material in array)
				{
					if (material)
					{
						material.SetColor(LightLOD.EmissionColorId, _color);
						if (flag)
						{
							material.EnableKeyword("_EMISSION");
						}
						else
						{
							material.DisableKeyword("_EMISSION");
						}
					}
				}
			}
		}
	}

	// Token: 0x06009644 RID: 38468 RVA: 0x0038D4D0 File Offset: 0x0038B6D0
	public void SetRange(float _range)
	{
		Light light = this.GetLight();
		this.lightRange = _range;
		this.lightRangeMaster = _range;
		light.range = _range;
		this.CalcViewDistance();
		if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsServer && base.enabled && light.enabled)
		{
			this.UnregisterFromLightManager();
			this.registeredPos = light.transform.position + Origin.position;
			this.registeredRange = LightManager.RegisterLight(light);
		}
	}

	// Token: 0x06009645 RID: 38469 RVA: 0x0038D548 File Offset: 0x0038B748
	public void TestRegistration()
	{
		if (this.myLight)
		{
			this.SetRange(this.lightRange);
		}
	}

	// Token: 0x06009646 RID: 38470 RVA: 0x0038D563 File Offset: 0x0038B763
	[PublicizedFrom(EAccessModifier.Private)]
	public void CalcViewDistance()
	{
		this.lightViewDistance = Utils.FastMax(this.MaxDistance, this.lightRangeMaster * 1.5f);
	}

	// Token: 0x06009647 RID: 38471 RVA: 0x0038D582 File Offset: 0x0038B782
	public void SetBlockEntityData(BlockEntityData _bed)
	{
		this.bed = _bed;
	}

	// Token: 0x06009648 RID: 38472 RVA: 0x0038D58B File Offset: 0x0038B78B
	public void SwitchOnOff(bool _isOn, bool _ignoreToggle = false)
	{
		if ((_ignoreToggle || this.bToggleable) && _isOn != this.bSwitchedOn)
		{
			this.bSwitchedOn = _isOn;
		}
		if (this.bSwitchedOn)
		{
			base.enabled = true;
		}
	}

	// Token: 0x06009649 RID: 38473 RVA: 0x0038D5B7 File Offset: 0x0038B7B7
	public void SetCulled(bool _culled)
	{
		this.isCulled = _culled;
		if (this.myLight)
		{
			this.myLight.enabled = !_culled;
		}
	}

	// Token: 0x0600964A RID: 38474 RVA: 0x0038D5DC File Offset: 0x0038B7DC
	public void OnDisable()
	{
		if (!string.IsNullOrEmpty(this.cyclingAudioClipPath) && this.cyclingAudioHandle != null)
		{
			this.cyclingAudioHandle.SetVolume(0f);
		}
		if (GameManager.Instance.World != null)
		{
			LightManager.LightChanged(this.selfT.position + Origin.position);
			if (GameLightManager.Instance != null)
			{
				GameLightManager.Instance.RemoveLight(this);
			}
		}
		this.UnregisterFromLightManager();
		this.parentT = null;
	}

	// Token: 0x0600964B RID: 38475 RVA: 0x0038D653 File Offset: 0x0038B853
	[PublicizedFrom(EAccessModifier.Private)]
	public void UnregisterFromLightManager()
	{
		if (this.registeredRange > 0f)
		{
			LightManager.UnRegisterLight(this.registeredPos, this.registeredRange);
			this.registeredRange = 0f;
		}
	}

	// Token: 0x0600964C RID: 38476 RVA: 0x0038D680 File Offset: 0x0038B880
	public void FrameUpdate(Vector3 _cameraPos)
	{
		bool flag = this.lightStateType > LightStateType.Static;
		this.priority = (float)(flag ? 1 : 0);
		if (this.bRenderingOff || !this.myLight)
		{
			return;
		}
		this.CheckInitialBlock();
		bool flag2 = this.bSwitchedOn && (!flag || this.lightState.CanBeOn);
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		if (!this.isCulled)
		{
			num = (this.selfT.position - _cameraPos).sqrMagnitude * this.DistanceScale;
			num2 = Mathf.Sqrt(num) - this.lightRange;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
		}
		float num3 = this.lightViewDistance;
		if (this.bPlayerPlacedLight)
		{
			num3 *= 1.2f;
		}
		if (LightLOD.DebugViewDistance > 0f)
		{
			num3 = Utils.FastMax(LightLOD.DebugViewDistance, this.lightRange + 0.01f);
		}
		float num4 = num3 * num3;
		float num5 = num / num4;
		float num6 = num3 - this.lightRange;
		if (flag2)
		{
			flag2 &= num2 < num6;
			if (this.lightStateType != LightStateType.Blinking)
			{
				flag2 &= num5 < (flag ? this.lightState.LODThreshold : 1f);
			}
		}
		if (flag2 && !this.bWorksUnderwater)
		{
			bool flag3 = false;
			if (this.waterLevelRecheckTime != 3.4028235E+38f)
			{
				if (Time.time >= this.waterLevelRecheckTime)
				{
					this.waterLevelRecheckTime = float.MaxValue;
					if (this.WaterLevelDirty)
					{
						this.waterLevelRecheckTime = Time.time + 0.5f;
					}
					this.WaterLevelDirty = false;
					flag3 = this.bed != null;
				}
			}
			else if (this.WaterLevelDirty)
			{
				this.WaterLevelDirty = false;
				flag3 = this.bed != null;
				if (flag3)
				{
					this.waterLevelRecheckTime = Time.time + 0.5f;
				}
			}
			if (flag3)
			{
				World world = GameManager.Instance.World;
				bool flag4 = world.IsWater(this.bed.pos.x, this.bed.pos.y + 1, this.bed.pos.z);
				if (!flag4 && world.IsWater(this.bed.pos))
				{
					flag4 = 0.6f + (float)this.bed.pos.y > base.transform.position.y;
				}
				if (this.isUnderwater != flag4)
				{
					this.isUnderwater = flag4;
				}
			}
			flag2 &= !this.isUnderwater;
		}
		if (flag2)
		{
			if (this.bPlayerPlacedLight)
			{
				if (num5 >= 0.64000005f)
				{
					this.myLight.shadows = LightShadows.None;
				}
				else if (num5 >= 0.0625f)
				{
					if (this.shadowStateMaster == LightShadows.Soft)
					{
						this.myLight.shadows = LightShadows.Hard;
					}
					this.myLight.shadowStrength = (1f - Utils.FastClamp01((num5 - 0.36f) / 0.28000003f)) * this.shadowStrengthMaster;
				}
				else
				{
					this.myLight.shadows = this.shadowStateMaster;
					this.myLight.shadowStrength = this.shadowStrengthMaster;
				}
			}
			float num7 = num2 / num6;
			float num8 = 1f - num7 * num7;
			this.myLight.intensity = this.lightIntensity * num8 * (flag ? this.lightState.Intensity : 1f);
			this.myLight.range = this.lightRange * 0.5f + this.lightRange * 0.5f * num8;
			this.SetEmissiveColor(flag ? this.lightState.Emissive : 1f);
			if (num8 < 0.9f && this.myLight.enabled)
			{
				this.priority = 1f;
			}
			if (flag && this.lightState.AudioFrequency > 0f && !string.IsNullOrEmpty(this.cyclingAudioClipPath))
			{
				float num9 = this.cyclingAudioPlayEveryNCycles * (1f / this.lightState.AudioFrequency);
				float num10 = (Time.time + this.cyclingAudioOffset) % num9;
				if (num10 < this.previousCycleTime)
				{
					this.cyclingAudioHandle = Manager.Play(this.selfT.position + Origin.position, this.cyclingAudioClipPath, -1, true, 1f);
				}
				this.previousCycleTime = num10;
			}
			if (this.bed != null)
			{
				Block block = this.bed.blockValue.Block;
				if (block.RadiusEffects != null)
				{
					GameManager.Instance.World.GetPrimaryPlayer().BlockRadiusEffectsApply(block, this.selfT.position + Origin.position);
				}
			}
		}
		else
		{
			this.SetEmissiveColor(false);
		}
		this.myLight.enabled = flag2;
		if (this.LitRootObject)
		{
			this.LitRootObject.SetActive(flag2);
		}
		if (this.audioPlayer)
		{
			this.audioPlayer.enabled = flag2;
		}
		if (this.lensFlare)
		{
			if (flag2 && num < 10f * num4)
			{
				float num11 = (1f - num / (num4 * 10f)) * this.lightIntensity * 0.33f * this.FlareBrightnessFactor;
				if (num11 > 1f)
				{
					num11 = 1f;
				}
				if (this.lightRange < 4f)
				{
					num11 *= this.lightRange * 0.25f;
				}
				this.lensFlare.brightness = num11;
				this.lensFlare.color = this.myLight.color;
				this.lensFlare.enabled = true;
			}
			else
			{
				this.lensFlare.enabled = false;
			}
		}
		base.enabled = this.bSwitchedOn;
	}

	// Token: 0x0600964D RID: 38477 RVA: 0x0038DC14 File Offset: 0x0038BE14
	public void SetRenderingOn()
	{
		this.bRenderingOff = false;
	}

	// Token: 0x0600964E RID: 38478 RVA: 0x0038DC1D File Offset: 0x0038BE1D
	public void SetRenderingOff()
	{
		this.bRenderingOff = true;
	}

	// Token: 0x04007091 RID: 28817
	public GameObject LitRootObject;

	// Token: 0x04007092 RID: 28818
	public Transform[] RefIlluminatedMaterials;

	// Token: 0x04007093 RID: 28819
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Material[][] cachedMaterials;

	// Token: 0x04007094 RID: 28820
	public Transform RefFlare;

	// Token: 0x04007095 RID: 28821
	public float MaxDistance = 30f;

	// Token: 0x04007096 RID: 28822
	public float DistanceScale = 1f;

	// Token: 0x04007097 RID: 28823
	public float FlareBrightnessFactor = 1f;

	// Token: 0x04007098 RID: 28824
	public bool bPlayerPlacedLight;

	// Token: 0x04007099 RID: 28825
	public bool bSwitchedOn;

	// Token: 0x0400709A RID: 28826
	public bool bToggleable = true;

	// Token: 0x0400709B RID: 28827
	public bool bWorksUnderwater = true;

	// Token: 0x0400709C RID: 28828
	public bool isHeld;

	// Token: 0x0400709D RID: 28829
	public Light otherLight;

	// Token: 0x0400709E RID: 28830
	public LightStateType lightStateStart;

	// Token: 0x0400709F RID: 28831
	public string cyclingAudioClipPath;

	// Token: 0x040070A0 RID: 28832
	public float cyclingAudioOffset;

	// Token: 0x040070A1 RID: 28833
	public float cyclingAudioPlayEveryNCycles = 1f;

	// Token: 0x040070A2 RID: 28834
	public bool EmissiveFromLightColorOn;

	// Token: 0x040070A3 RID: 28835
	public Color EmissiveColor = Color.white;

	// Token: 0x040070A4 RID: 28836
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static readonly Color EmissiveColorOff = Color.black;

	// Token: 0x040070A5 RID: 28837
	public float StateRate = 1f;

	// Token: 0x040070A6 RID: 28838
	public float FluxDelay = 1f;

	// Token: 0x040070A7 RID: 28839
	public static float DebugViewDistance;

	// Token: 0x040070A8 RID: 28840
	public LightLOD.MaxIntensityEvent MaxIntensityChanged;

	// Token: 0x040070A9 RID: 28841
	public bool WaterLevelDirty;

	// Token: 0x040070AA RID: 28842
	public float priority;

	// Token: 0x040070AB RID: 28843
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool isCulled;

	// Token: 0x040070AC RID: 28844
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform selfT;

	// Token: 0x040070AD RID: 28845
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform parentT;

	// Token: 0x040070AE RID: 28846
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

	// Token: 0x040070AF RID: 28847
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool hasInitialized;

	// Token: 0x040070B0 RID: 28848
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public BlockEntityData bed;

	// Token: 0x040070B1 RID: 28849
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool isInitialBlockDone;

	// Token: 0x040070B2 RID: 28850
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Light myLight;

	// Token: 0x040070B3 RID: 28851
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float lightIntensityMaster;

	// Token: 0x040070B4 RID: 28852
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float lightIntensity;

	// Token: 0x040070B5 RID: 28853
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float lightRangeMaster;

	// Token: 0x040070B6 RID: 28854
	[NonSerialized]
	public float lightRange;

	// Token: 0x040070B7 RID: 28855
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float lightViewDistance;

	// Token: 0x040070B8 RID: 28856
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool bRenderingOff;

	// Token: 0x040070B9 RID: 28857
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LensFlare lensFlare;

	// Token: 0x040070BA RID: 28858
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float[] maxLightPowerValues;

	// Token: 0x040070BB RID: 28859
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 registeredPos;

	// Token: 0x040070BC RID: 28860
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float registeredRange;

	// Token: 0x040070BD RID: 28861
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LightStateType lightStateType;

	// Token: 0x040070BE RID: 28862
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LightState lightState;

	// Token: 0x040070BF RID: 28863
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LightShadows shadowStateMaster;

	// Token: 0x040070C0 RID: 28864
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float shadowStrengthMaster;

	// Token: 0x040070C1 RID: 28865
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public AudioPlayer audioPlayer;

	// Token: 0x040070C2 RID: 28866
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Handle cyclingAudioHandle;

	// Token: 0x040070C3 RID: 28867
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool isUnderwater;

	// Token: 0x040070C4 RID: 28868
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float waterLevelRecheckTime;

	// Token: 0x040070C5 RID: 28869
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Color? lastEmissiveColor;

	// Token: 0x040070C6 RID: 28870
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float previousCycleTime;

	// Token: 0x0200127F RID: 4735
	// (Invoke) Token: 0x06009652 RID: 38482
	public delegate void MaxIntensityEvent();
}
