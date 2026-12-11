using System;
using UnityEngine;

// Token: 0x020015B2 RID: 5554
[RequireComponent(typeof(Rigidbody))]
public class vp_RigidbodyImpulse : MonoBehaviour
{
	// Token: 0x0600AD4C RID: 44364 RVA: 0x0040AE57 File Offset: 0x00409057
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x0600AD4D RID: 44365 RVA: 0x0040AE68 File Offset: 0x00409068
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Rigidbody == null)
		{
			return;
		}
		if (this.RigidbodyForce != Vector3.zero)
		{
			this.m_Rigidbody.AddForce(this.RigidbodyForce, ForceMode.Impulse);
		}
		if (this.RigidbodySpin != 0f)
		{
			this.m_Rigidbody.AddTorque(global::UnityEngine.Random.rotation.eulerAngles * this.RigidbodySpin);
		}
	}

	// Token: 0x04008030 RID: 32816
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Rigidbody m_Rigidbody;

	// Token: 0x04008031 RID: 32817
	public Vector3 RigidbodyForce = new Vector3(0f, 5f, 0f);

	// Token: 0x04008032 RID: 32818
	public float RigidbodySpin = 0.2f;
}
