using System;
using UnityEngine;

// Token: 0x020015B3 RID: 5555
[RequireComponent(typeof(Rigidbody))]
public class vp_RigidbodyImpulse_random : MonoBehaviour
{
	// Token: 0x0600AD4F RID: 44367 RVA: 0x0040AF05 File Offset: 0x00409105
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x0600AD50 RID: 44368 RVA: 0x0040AF14 File Offset: 0x00409114
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Rigidbody == null)
		{
			return;
		}
		Vector3 vector = new Vector3(global::UnityEngine.Random.Range(this.minForce.x, this.maxForce.x), global::UnityEngine.Random.Range(this.minForce.y, this.maxForce.y), global::UnityEngine.Random.Range(this.minForce.z, this.maxForce.z));
		float num = global::UnityEngine.Random.Range(this.minRigidBodySpin, this.maxRigidBodySpin);
		if (vector != Vector3.zero)
		{
			this.m_Rigidbody.AddForce(vector, ForceMode.Impulse);
		}
		if (num != 0f)
		{
			this.m_Rigidbody.AddTorque(global::UnityEngine.Random.rotation.eulerAngles * num);
		}
	}

	// Token: 0x04008033 RID: 32819
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Rigidbody m_Rigidbody;

	// Token: 0x04008034 RID: 32820
	public float minRigidBodySpin = 0.2f;

	// Token: 0x04008035 RID: 32821
	public float maxRigidBodySpin = 0.2f;

	// Token: 0x04008036 RID: 32822
	public Vector3 minForce = new Vector3(0f, 0f, 0f);

	// Token: 0x04008037 RID: 32823
	public Vector3 maxForce = new Vector3(0f, 0f, 0f);
}
