using System;
using UnityEngine;

// Token: 0x020003CC RID: 972
public class AutoTurretController : MonoBehaviour, IPowerSystemCamera
{
	// Token: 0x1700037A RID: 890
	// (get) Token: 0x06001D1E RID: 7454 RVA: 0x000AF5E1 File Offset: 0x000AD7E1
	// (set) Token: 0x06001D1F RID: 7455 RVA: 0x000AF5E9 File Offset: 0x000AD7E9
	public int UserAccessingId
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	} = -1;

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x06001D20 RID: 7456 RVA: 0x000AF5F2 File Offset: 0x000AD7F2
	public bool IsTurning
	{
		get
		{
			return this.YawController.IsTurning || this.PitchController.IsTurning;
		}
	}

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000AF60E File Offset: 0x000AD80E
	// (set) Token: 0x06001D22 RID: 7458 RVA: 0x000AF616 File Offset: 0x000AD816
	public TileEntityPoweredRangedTrap TileEntity
	{
		get
		{
			return this.tileEntity;
		}
		set
		{
			this.tileEntity = value;
			this.FireController.TileEntity = value;
		}
	}

	// Token: 0x06001D23 RID: 7459 RVA: 0x000AF62B File Offset: 0x000AD82B
	public void OnDestroy()
	{
		this.Cleanup();
		if (this.ConeMaterial != null)
		{
			global::UnityEngine.Object.Destroy(this.ConeMaterial);
		}
	}

	// Token: 0x06001D24 RID: 7460 RVA: 0x000AF64C File Offset: 0x000AD84C
	public void Init(DynamicProperties _properties)
	{
		this.IsOn = false;
		this.FireController.Cone = this.Cone;
		this.FireController.Laser = this.Laser;
		this.FireController.Init(_properties, this);
		this.PitchController.Init(_properties);
		this.YawController.Init(_properties);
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
		}
		WireManager.Instance.AddPulseObject(this.Cone.gameObject);
	}

	// Token: 0x06001D25 RID: 7461 RVA: 0x000AF744 File Offset: 0x000AD944
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		if (this.FireController.IsOn && !this.IsOn)
		{
			this.FireController.OnPoweredOff();
		}
		this.FireController.IsOn = this.IsOn;
		if (this.IsOn)
		{
			this.YawController.UpdateYaw();
			this.PitchController.UpdatePitch();
		}
	}

	// Token: 0x06001D26 RID: 7462 RVA: 0x000AF7A0 File Offset: 0x000AD9A0
	public void SetConeVisible(bool visible)
	{
		if (this.Cone != null)
		{
			this.Cone.gameObject.SetActive(visible);
		}
	}

	// Token: 0x06001D27 RID: 7463 RVA: 0x000AF7C1 File Offset: 0x000AD9C1
	public void SetLaserVisible(bool visible)
	{
		if (this.Laser != null)
		{
			this.Laser.gameObject.SetActive(visible);
		}
	}

	// Token: 0x06001D28 RID: 7464 RVA: 0x000AF7E2 File Offset: 0x000AD9E2
	public void SetPitch(float pitch)
	{
		this.TileEntity.CenteredPitch = pitch;
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x000AF7F0 File Offset: 0x000AD9F0
	public void SetYaw(float yaw)
	{
		this.TileEntity.CenteredYaw = yaw;
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x000AF7FE File Offset: 0x000AD9FE
	public float GetPitch()
	{
		return this.TileEntity.CenteredPitch;
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x000AF80B File Offset: 0x000ADA0B
	public float GetYaw()
	{
		return this.TileEntity.CenteredYaw;
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x000AF818 File Offset: 0x000ADA18
	public Transform GetCameraTransform()
	{
		return this.Cone;
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x000AF820 File Offset: 0x000ADA20
	public void SetUserAccessing(int userAccessingId)
	{
		this.UserAccessingId = userAccessingId;
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x000AF829 File Offset: 0x000ADA29
	public void Cleanup()
	{
		if (this.Cone != null && WireManager.HasInstance)
		{
			WireManager.Instance.RemovePulseObject(this.Cone.gameObject);
		}
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x000AF856 File Offset: 0x000ADA56
	public void SetConeColor(Color _color)
	{
		if (this.ConeMaterial != null)
		{
			this.ConeMaterial.SetColor("_Color", _color);
		}
	}

	// Token: 0x06001D30 RID: 7472 RVA: 0x000AF877 File Offset: 0x000ADA77
	public Color GetOriginalConeColor()
	{
		return this.ConeColor;
	}

	// Token: 0x06001D31 RID: 7473 RVA: 0x000AF7A0 File Offset: 0x000AD9A0
	public void SetConeActive(bool _active)
	{
		if (this.Cone != null)
		{
			this.Cone.gameObject.SetActive(_active);
		}
	}

	// Token: 0x06001D32 RID: 7474 RVA: 0x000AF87F File Offset: 0x000ADA7F
	public bool GetConeActive()
	{
		return this.Cone != null && this.Cone.gameObject.activeSelf;
	}

	// Token: 0x06001D33 RID: 7475 RVA: 0x000AF8A1 File Offset: 0x000ADAA1
	public bool HasCone()
	{
		return this.Cone != null;
	}

	// Token: 0x06001D34 RID: 7476 RVA: 0x000AF8AF File Offset: 0x000ADAAF
	public bool HasLaser()
	{
		return this.Laser != null;
	}

	// Token: 0x06001D35 RID: 7477 RVA: 0x000027FC File Offset: 0x000009FC
	public void SetLaserColor(Color _color)
	{
	}

	// Token: 0x06001D36 RID: 7478 RVA: 0x000AF8BD File Offset: 0x000ADABD
	public Color GetOriginalLaserColor()
	{
		return Color.black;
	}

	// Token: 0x06001D37 RID: 7479 RVA: 0x000AF7C1 File Offset: 0x000AD9C1
	public void SetLaserActive(bool _active)
	{
		if (this.Laser != null)
		{
			this.Laser.gameObject.SetActive(_active);
		}
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x000AF8C4 File Offset: 0x000ADAC4
	public bool GetLaserActive()
	{
		return this.Laser != null && this.Laser.gameObject.activeSelf;
	}

	// Token: 0x0400130F RID: 4879
	public AutoTurretYawLerp YawController;

	// Token: 0x04001310 RID: 4880
	public AutoTurretPitchLerp PitchController;

	// Token: 0x04001311 RID: 4881
	public AutoTurretFireController FireController;

	// Token: 0x04001312 RID: 4882
	public Transform Laser;

	// Token: 0x04001313 RID: 4883
	public Transform Cone;

	// Token: 0x04001314 RID: 4884
	public Material ConeMaterial;

	// Token: 0x04001315 RID: 4885
	public Color ConeColor;

	// Token: 0x04001316 RID: 4886
	public bool IsOn;

	// Token: 0x04001318 RID: 4888
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public TileEntityPoweredRangedTrap tileEntity;
}
