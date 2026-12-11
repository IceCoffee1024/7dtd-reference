using System;
using System.Globalization;
using UnityEngine;

// Token: 0x020003D1 RID: 977
public class AutoTurretYawLerp : MonoBehaviour
{
	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000B17B4 File Offset: 0x000AF9B4
	// (set) Token: 0x06001D66 RID: 7526 RVA: 0x000B17BC File Offset: 0x000AF9BC
	public float Yaw { get; set; }

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06001D67 RID: 7527 RVA: 0x000B17C8 File Offset: 0x000AF9C8
	public float CurrentYaw
	{
		get
		{
			return this.myTransform.localRotation.eulerAngles.y - this.BaseRotation.y;
		}
	}

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06001D68 RID: 7528 RVA: 0x000B17F9 File Offset: 0x000AF9F9
	// (set) Token: 0x06001D69 RID: 7529 RVA: 0x000B1801 File Offset: 0x000AFA01
	public bool IsTurning
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x000B180C File Offset: 0x000AFA0C
	public void Init(DynamicProperties _properties)
	{
		if (_properties.Values.ContainsKey("TurnSpeed"))
		{
			this.degreesPerSecond = StringParsers.ParseFloat(_properties.Values["TurnSpeed"], 0, -1, NumberStyles.Any);
		}
		if (_properties.Values.ContainsKey("TurnSpeedIdle"))
		{
			this.idleDegreesPerSecond = StringParsers.ParseFloat(_properties.Values["TurnSpeedIdle"], 0, -1, NumberStyles.Any);
		}
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x000B1881 File Offset: 0x000AFA81
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.myTransform = base.transform;
	}

	// Token: 0x06001D6C RID: 7532 RVA: 0x000B188F File Offset: 0x000AFA8F
	public void SetYaw()
	{
		this.myTransform.localRotation = Quaternion.Euler(this.BaseRotation.x, this.BaseRotation.y + this.Yaw, this.BaseRotation.z);
	}

	// Token: 0x06001D6D RID: 7533 RVA: 0x000B18CC File Offset: 0x000AFACC
	public void UpdateYaw()
	{
		float num = Mathf.LerpAngle(this.myTransform.localRotation.eulerAngles.y, this.BaseRotation.y + this.Yaw, Time.deltaTime * (this.IdleScan ? this.idleDegreesPerSecond : this.degreesPerSecond));
		this.myTransform.localRotation = Quaternion.Euler(this.BaseRotation.x, num, this.BaseRotation.z);
		this.IsTurning = (int)num != (int)((this.BaseRotation.y + this.Yaw) * 100f);
	}

	// Token: 0x0400135C RID: 4956
	public Vector3 BaseRotation = Vector3.zero;

	// Token: 0x0400135E RID: 4958
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float degreesPerSecond = 11.25f;

	// Token: 0x0400135F RID: 4959
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float idleDegreesPerSecond = 0.5f;

	// Token: 0x04001360 RID: 4960
	public bool IdleScan;

	// Token: 0x04001361 RID: 4961
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Transform myTransform;
}
