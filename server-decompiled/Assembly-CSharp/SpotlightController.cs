using System;
using UnityEngine;

// Token: 0x020003DE RID: 990
public class SpotlightController : MonoBehaviour, IPowerSystemCamera
{
	// Token: 0x17000394 RID: 916
	// (get) Token: 0x06001DE0 RID: 7648 RVA: 0x000B6091 File Offset: 0x000B4291
	// (set) Token: 0x06001DE1 RID: 7649 RVA: 0x000B6099 File Offset: 0x000B4299
	public int UserAccessingId
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	} = -1;

	// Token: 0x06001DE2 RID: 7650 RVA: 0x000B60A4 File Offset: 0x000B42A4
	public void Init(DynamicProperties _properties)
	{
		if (this.initialized)
		{
			return;
		}
		this.initialized = true;
		if (this.Cone != null)
		{
			MeshRenderer component = this.Cone.GetComponent<MeshRenderer>();
			if (component != null)
			{
				if (component.material != null)
				{
					this.ConeMaterial = component.material;
					this.ConeColor = this.ConeMaterial.GetColor("_Color");
				}
				else if (component.sharedMaterial != null)
				{
					this.ConeMaterial = component.sharedMaterial;
					this.ConeColor = this.ConeMaterial.GetColor("_Color");
				}
			}
			this.Cone.gameObject.SetActive(false);
		}
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x000B615C File Offset: 0x000B435C
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (this.TileEntity == null)
		{
			return;
		}
		if (this.TileEntity.IsPowered && this.UserAccessingId == -1)
		{
			if (this.TileEntity.IsPowered)
			{
				if (this.YawController.Yaw != this.TileEntity.CenteredYaw)
				{
					this.YawController.Yaw = Mathf.Lerp(this.YawController.Yaw, this.TileEntity.CenteredYaw, Time.deltaTime * this.degreesPerSecond);
					this.YawController.UpdateYaw();
				}
				if (this.PitchController.Pitch != this.TileEntity.CenteredPitch)
				{
					this.PitchController.Pitch = Mathf.Lerp(this.PitchController.Pitch, this.TileEntity.CenteredPitch, Time.deltaTime * this.degreesPerSecond);
					this.PitchController.UpdatePitch();
				}
			}
			this.IsOn &= this.TileEntity.IsPowered;
			if (this.LightScript.bSwitchedOn != this.IsOn)
			{
				this.UpdateEmissionColor(this.IsOn);
				this.LightScript.bSwitchedOn = this.IsOn;
			}
			return;
		}
		if (this.UserAccessingId != -1)
		{
			this.YawController.Yaw = this.TileEntity.CenteredYaw;
			this.YawController.UpdateYaw();
			this.PitchController.Pitch = this.TileEntity.CenteredPitch;
			this.PitchController.UpdatePitch();
			return;
		}
		if (!this.TileEntity.IsPowered)
		{
			if (this.YawController.Yaw != this.TileEntity.CenteredYaw)
			{
				this.YawController.Yaw = this.TileEntity.CenteredYaw;
				this.YawController.SetYaw();
			}
			if (this.PitchController.Pitch != this.TileEntity.CenteredPitch)
			{
				this.PitchController.Pitch = this.TileEntity.CenteredPitch;
				this.PitchController.SetPitch();
			}
		}
	}

	// Token: 0x06001DE4 RID: 7652 RVA: 0x000B635C File Offset: 0x000B455C
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateEmissionColor(bool isPowered)
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		if (componentsInChildren != null)
		{
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].material != componentsInChildren[i].sharedMaterial)
				{
					componentsInChildren[i].material = new Material(componentsInChildren[i].sharedMaterial);
				}
				if (isPowered)
				{
					componentsInChildren[i].material.SetColor("_EmissionColor", Color.white);
				}
				else
				{
					componentsInChildren[i].material.SetColor("_EmissionColor", Color.black);
				}
				componentsInChildren[i].sharedMaterial = componentsInChildren[i].material;
			}
		}
	}

	// Token: 0x06001DE5 RID: 7653 RVA: 0x000B63F5 File Offset: 0x000B45F5
	public void SetPitch(float pitch)
	{
		this.TileEntity.CenteredPitch = pitch;
	}

	// Token: 0x06001DE6 RID: 7654 RVA: 0x000B6403 File Offset: 0x000B4603
	public void SetYaw(float yaw)
	{
		this.TileEntity.CenteredYaw = yaw;
	}

	// Token: 0x06001DE7 RID: 7655 RVA: 0x000B6411 File Offset: 0x000B4611
	public float GetPitch()
	{
		return this.TileEntity.CenteredPitch;
	}

	// Token: 0x06001DE8 RID: 7656 RVA: 0x000B641E File Offset: 0x000B461E
	public float GetYaw()
	{
		return this.TileEntity.CenteredYaw;
	}

	// Token: 0x06001DE9 RID: 7657 RVA: 0x0001FF22 File Offset: 0x0001E122
	public Transform GetCameraTransform()
	{
		return null;
	}

	// Token: 0x06001DEA RID: 7658 RVA: 0x000B642B File Offset: 0x000B462B
	public void SetUserAccessing(int userAccessingId)
	{
		this.UserAccessingId = userAccessingId;
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000B6434 File Offset: 0x000B4634
	public void SetConeColor(Color _color)
	{
		if (this.ConeMaterial != null)
		{
			this.ConeMaterial.SetColor("_Color", _color);
		}
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000B6455 File Offset: 0x000B4655
	public Color GetOriginalConeColor()
	{
		return this.ConeColor;
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000B645D File Offset: 0x000B465D
	public void SetConeActive(bool _active)
	{
		if (this.Cone != null)
		{
			this.Cone.gameObject.SetActive(_active);
		}
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000B647E File Offset: 0x000B467E
	public bool GetConeActive()
	{
		return this.Cone != null && this.Cone.gameObject.activeSelf;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000B64A0 File Offset: 0x000B46A0
	public bool HasCone()
	{
		return this.Cone != null;
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool HasLaser()
	{
		return false;
	}

	// Token: 0x06001DF1 RID: 7665 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetLaserColor(Color _color)
	{
	}

	// Token: 0x06001DF2 RID: 7666 RVA: 0x000AF8BD File Offset: 0x000ADABD
	public Color GetOriginalLaserColor()
	{
		return Color.black;
	}

	// Token: 0x06001DF3 RID: 7667 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetLaserActive(bool _active)
	{
	}

	// Token: 0x06001DF4 RID: 7668 RVA: 0x00010C96 File Offset: 0x0000EE96
	public bool GetLaserActive()
	{
		return false;
	}

	// Token: 0x040013FD RID: 5117
	public AutoTurretYawLerp YawController;

	// Token: 0x040013FE RID: 5118
	public AutoTurretPitchLerp PitchController;

	// Token: 0x040013FF RID: 5119
	public LightLOD LightScript;

	// Token: 0x04001400 RID: 5120
	public Transform Cone;

	// Token: 0x04001401 RID: 5121
	public Material ConeMaterial;

	// Token: 0x04001402 RID: 5122
	public Color ConeColor;

	// Token: 0x04001403 RID: 5123
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float degreesPerSecond = 11.25f;

	// Token: 0x04001404 RID: 5124
	public bool IsOn;

	// Token: 0x04001405 RID: 5125
	public TileEntityPowered TileEntity;

	// Token: 0x04001407 RID: 5127
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool initialized;
}
