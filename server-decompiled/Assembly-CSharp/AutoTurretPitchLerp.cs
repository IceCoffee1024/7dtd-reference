using System;
using System.Globalization;
using UnityEngine;

// Token: 0x020003D0 RID: 976
public class AutoTurretPitchLerp : MonoBehaviour
{
	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06001D5B RID: 7515 RVA: 0x000B15F6 File Offset: 0x000AF7F6
	// (set) Token: 0x06001D5C RID: 7516 RVA: 0x000B15FE File Offset: 0x000AF7FE
	public float Pitch { get; set; }

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06001D5D RID: 7517 RVA: 0x000B1608 File Offset: 0x000AF808
	public float CurrentPitch
	{
		get
		{
			return this.myTransform.localRotation.eulerAngles.x - this.BaseRotation.x;
		}
	}

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06001D5E RID: 7518 RVA: 0x000B1639 File Offset: 0x000AF839
	// (set) Token: 0x06001D5F RID: 7519 RVA: 0x000B1641 File Offset: 0x000AF841
	public bool IsTurning
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x000B164A File Offset: 0x000AF84A
	public void Init(DynamicProperties _properties)
	{
		if (_properties.Values.ContainsKey("TurnSpeed"))
		{
			this.degreesPerSecond = StringParsers.ParseFloat(_properties.Values["TurnSpeed"], 0, -1, NumberStyles.Any);
		}
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x000B1680 File Offset: 0x000AF880
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.myTransform = base.transform;
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x000B168E File Offset: 0x000AF88E
	public void SetPitch()
	{
		this.myTransform.localRotation = Quaternion.Euler(this.BaseRotation.x + this.Pitch, this.BaseRotation.y, this.BaseRotation.z);
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x000B16C8 File Offset: 0x000AF8C8
	public void UpdatePitch()
	{
		int num = (int)(this.myTransform.localRotation.eulerAngles.x * 1000f);
		this.myTransform.localRotation = Quaternion.Euler(Mathf.LerpAngle(this.myTransform.localRotation.eulerAngles.x, this.BaseRotation.x + this.Pitch, Time.deltaTime * ((this.IdleScan ? 0.25f : 1f) * this.degreesPerSecond)), this.BaseRotation.y, this.BaseRotation.z);
		this.IsTurning = (int)(this.myTransform.localRotation.eulerAngles.x * 1000f) != num;
	}

	// Token: 0x04001356 RID: 4950
	public Vector3 BaseRotation = Vector3.zero;

	// Token: 0x04001358 RID: 4952
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float degreesPerSecond = 11.25f;

	// Token: 0x04001359 RID: 4953
	public bool IdleScan;

	// Token: 0x0400135A RID: 4954
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform myTransform;
}
