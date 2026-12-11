using System;
using UnityEngine;

// Token: 0x020015E8 RID: 5608
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(vp_DamageHandler))]
public class vp_Grenade : MonoBehaviour
{
	// Token: 0x0600AF06 RID: 44806 RVA: 0x00415B6A File Offset: 0x00413D6A
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x0600AF07 RID: 44807 RVA: 0x00415B78 File Offset: 0x00413D78
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		vp_Timer.In(this.LifeTime, delegate
		{
			base.transform.SendMessage("DieBySources", new Transform[] { this.m_Source, this.m_OriginalSource }, SendMessageOptions.DontRequireReceiver);
		}, null);
	}

	// Token: 0x0600AF08 RID: 44808 RVA: 0x00415B94 File Offset: 0x00413D94
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Rigidbody == null)
		{
			return;
		}
		if (this.RigidbodyForce != 0f)
		{
			this.m_Rigidbody.AddForce(base.transform.forward * this.RigidbodyForce, ForceMode.Impulse);
		}
		if (this.RigidbodySpin != 0f)
		{
			this.m_Rigidbody.AddTorque(global::UnityEngine.Random.rotation.eulerAngles * this.RigidbodySpin);
		}
	}

	// Token: 0x0600AF09 RID: 44809 RVA: 0x00415C0F File Offset: 0x00413E0F
	public void SetSource(Transform source)
	{
		this.m_Source = base.transform;
		this.m_OriginalSource = source;
	}

	// Token: 0x0400822C RID: 33324
	public float LifeTime = 3f;

	// Token: 0x0400822D RID: 33325
	public float RigidbodyForce = 10f;

	// Token: 0x0400822E RID: 33326
	public float RigidbodySpin;

	// Token: 0x0400822F RID: 33327
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Rigidbody m_Rigidbody;

	// Token: 0x04008230 RID: 33328
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform m_Source;

	// Token: 0x04008231 RID: 33329
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Transform m_OriginalSource;
}
