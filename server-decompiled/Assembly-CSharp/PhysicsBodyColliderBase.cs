using System;
using System.IO;
using UnityEngine;

// Token: 0x02000911 RID: 2321
public abstract class PhysicsBodyColliderBase : IBodyColliderInstance
{
	// Token: 0x060042A0 RID: 17056 RVA: 0x001A2D50 File Offset: 0x001A0F50
	public PhysicsBodyColliderBase(Transform _transform, PhysicsBodyColliderConfiguration _config)
	{
		this.transform = _transform;
		this.config = _config;
		this.rigidBody = _transform.GetComponent<Rigidbody>();
		if (this.rigidBody == null)
		{
			this.rigidBody = _transform.gameObject.AddComponent<Rigidbody>();
		}
		this.transform.tag = this.config.Tag;
		this.transform.gameObject.layer = this.config.CollisionLayer;
		this.enableRigidBody(false);
	}

	// Token: 0x060042A1 RID: 17057 RVA: 0x000883A8 File Offset: 0x000865A8
	public void WriteToXML(TextWriter stream)
	{
		throw new NotImplementedException();
	}

	// Token: 0x17000729 RID: 1833
	// (get) Token: 0x060042A2 RID: 17058 RVA: 0x001A2DD4 File Offset: 0x001A0FD4
	public Transform Transform
	{
		get
		{
			return this.transform;
		}
	}

	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x060042A3 RID: 17059 RVA: 0x001A2DDC File Offset: 0x001A0FDC
	public PhysicsBodyColliderConfiguration Config
	{
		get
		{
			return this.config;
		}
	}

	// Token: 0x1700072B RID: 1835
	// (set) Token: 0x060042A4 RID: 17060
	public abstract EnumColliderMode ColliderMode { set; }

	// Token: 0x060042A5 RID: 17061 RVA: 0x001A2DE4 File Offset: 0x001A0FE4
	[PublicizedFrom(EAccessModifier.Protected)]
	public void enableRigidBody(bool _enabled)
	{
		if (this.rigidBody)
		{
			bool isKinematic = this.rigidBody.isKinematic;
			this.rigidBody.isKinematic = !_enabled;
			if (_enabled)
			{
				if (isKinematic)
				{
					this.rigidBody.velocity = Vector3.zero;
					this.rigidBody.angularVelocity = Vector3.zero;
				}
				this.rigidBody.useGravity = true;
				this.rigidBody.interpolation = RigidbodyInterpolation.Interpolate;
				return;
			}
			this.rigidBody.interpolation = RigidbodyInterpolation.None;
		}
	}

	// Token: 0x0400362B RID: 13867
	[PublicizedFrom(EAccessModifier.Private)]
	public Rigidbody rigidBody;

	// Token: 0x0400362C RID: 13868
	[PublicizedFrom(EAccessModifier.Private)]
	public Transform transform;

	// Token: 0x0400362D RID: 13869
	[PublicizedFrom(EAccessModifier.Private)]
	public PhysicsBodyColliderConfiguration config;
}
