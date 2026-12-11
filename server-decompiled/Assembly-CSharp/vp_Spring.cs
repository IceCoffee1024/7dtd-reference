using System;
using UnityEngine;

// Token: 0x020015B5 RID: 5557
public class vp_Spring
{
	// Token: 0x1700143F RID: 5183
	// (get) Token: 0x0600AD55 RID: 44373 RVA: 0x0040B086 File Offset: 0x00409286
	// (set) Token: 0x0600AD56 RID: 44374 RVA: 0x0040B08E File Offset: 0x0040928E
	public bool SdtdStopping { get; set; }

	// Token: 0x17001440 RID: 5184
	// (get) Token: 0x0600AD57 RID: 44375 RVA: 0x0040B097 File Offset: 0x00409297
	// (set) Token: 0x0600AD58 RID: 44376 RVA: 0x0040B09F File Offset: 0x0040929F
	public Transform Transform
	{
		get
		{
			return this.m_Transform;
		}
		set
		{
			this.m_Transform = value;
			this.RefreshUpdateMode();
		}
	}

	// Token: 0x0600AD59 RID: 44377 RVA: 0x0040B0B0 File Offset: 0x004092B0
	public vp_Spring(Transform transform, vp_Spring.UpdateMode mode, bool autoUpdate = true)
	{
		this.Mode = mode;
		this.Transform = transform;
		this.m_AutoUpdate = autoUpdate;
	}

	// Token: 0x0600AD5A RID: 44378 RVA: 0x0040B1A4 File Offset: 0x004093A4
	public void FixedUpdate()
	{
		if (this.m_VelocityFadeInEndTime > Time.time)
		{
			this.m_VelocityFadeInCap = Mathf.Clamp01(1f - (this.m_VelocityFadeInEndTime - Time.time) / this.m_VelocityFadeInLength);
		}
		else
		{
			this.m_VelocityFadeInCap = 1f;
		}
		if (this.m_SoftForceFrame[0] != Vector3.zero)
		{
			this.AddForceInternal(this.m_SoftForceFrame[0]);
			for (int i = 0; i < 120; i++)
			{
				this.m_SoftForceFrame[i] = ((i < 119) ? this.m_SoftForceFrame[i + 1] : Vector3.zero);
				if (this.m_SoftForceFrame[i] == Vector3.zero)
				{
					break;
				}
			}
		}
		this.Calculate();
		this.m_UpdateFunc();
	}

	// Token: 0x0600AD5B RID: 44379 RVA: 0x0040B275 File Offset: 0x00409475
	[PublicizedFrom(EAccessModifier.Private)]
	public void Position()
	{
		this.m_Transform.localPosition = this.State;
	}

	// Token: 0x0600AD5C RID: 44380 RVA: 0x0040B288 File Offset: 0x00409488
	[PublicizedFrom(EAccessModifier.Private)]
	public void Rotation()
	{
		this.m_Transform.localEulerAngles = this.State;
	}

	// Token: 0x0600AD5D RID: 44381 RVA: 0x0040B29B File Offset: 0x0040949B
	[PublicizedFrom(EAccessModifier.Private)]
	public void Scale()
	{
		this.m_Transform.localScale = this.State;
	}

	// Token: 0x0600AD5E RID: 44382 RVA: 0x0040B2AE File Offset: 0x004094AE
	[PublicizedFrom(EAccessModifier.Private)]
	public void PositionAdditiveLocal()
	{
		this.m_Transform.localPosition += this.State;
	}

	// Token: 0x0600AD5F RID: 44383 RVA: 0x0040B2CC File Offset: 0x004094CC
	[PublicizedFrom(EAccessModifier.Private)]
	public void PositionAdditiveGlobal()
	{
		this.m_Transform.position += this.State;
	}

	// Token: 0x0600AD60 RID: 44384 RVA: 0x0040B2EA File Offset: 0x004094EA
	[PublicizedFrom(EAccessModifier.Private)]
	public void PositionAdditiveSelf()
	{
		this.m_Transform.Translate(this.State, this.m_Transform);
	}

	// Token: 0x0600AD61 RID: 44385 RVA: 0x0040B303 File Offset: 0x00409503
	[PublicizedFrom(EAccessModifier.Private)]
	public void RotationAdditiveLocal()
	{
		this.m_Transform.localEulerAngles += this.State;
	}

	// Token: 0x0600AD62 RID: 44386 RVA: 0x0040B321 File Offset: 0x00409521
	[PublicizedFrom(EAccessModifier.Private)]
	public void RotationAdditiveGlobal()
	{
		this.m_Transform.eulerAngles += this.State;
	}

	// Token: 0x0600AD63 RID: 44387 RVA: 0x0040B33F File Offset: 0x0040953F
	[PublicizedFrom(EAccessModifier.Private)]
	public void ScaleAdditiveLocal()
	{
		this.m_Transform.localScale += this.State;
	}

	// Token: 0x0600AD64 RID: 44388 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void None()
	{
	}

	// Token: 0x0600AD65 RID: 44389 RVA: 0x0040B360 File Offset: 0x00409560
	[PublicizedFrom(EAccessModifier.Protected)]
	public void RefreshUpdateMode()
	{
		this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.None);
		switch (this.Mode)
		{
		case vp_Spring.UpdateMode.Position:
			this.State = this.m_Transform.localPosition;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.Position);
			}
			break;
		case vp_Spring.UpdateMode.PositionAdditiveLocal:
			this.State = this.m_Transform.localPosition;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.PositionAdditiveLocal);
			}
			break;
		case vp_Spring.UpdateMode.PositionAdditiveGlobal:
			this.State = this.m_Transform.position;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.PositionAdditiveGlobal);
			}
			break;
		case vp_Spring.UpdateMode.PositionAdditiveSelf:
			this.State = this.m_Transform.position;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.PositionAdditiveSelf);
			}
			break;
		case vp_Spring.UpdateMode.Rotation:
			this.State = this.m_Transform.localEulerAngles;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.Rotation);
			}
			break;
		case vp_Spring.UpdateMode.RotationAdditiveLocal:
			this.State = this.m_Transform.localEulerAngles;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.RotationAdditiveLocal);
			}
			break;
		case vp_Spring.UpdateMode.RotationAdditiveGlobal:
			this.State = this.m_Transform.eulerAngles;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.RotationAdditiveGlobal);
			}
			break;
		case vp_Spring.UpdateMode.Scale:
			this.State = this.m_Transform.localScale;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.Scale);
			}
			break;
		case vp_Spring.UpdateMode.ScaleAdditiveLocal:
			this.State = this.m_Transform.localScale;
			if (this.m_AutoUpdate)
			{
				this.m_UpdateFunc = new vp_Spring.UpdateDelegate(this.ScaleAdditiveLocal);
			}
			break;
		}
		this.RestState = this.State;
	}

	// Token: 0x0600AD66 RID: 44390 RVA: 0x0040B578 File Offset: 0x00409778
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Calculate()
	{
		if ((!this.SdtdStopping) ? (this.State == this.RestState) : (this.m_Velocity.sqrMagnitude <= this.MinVelocity * this.MinVelocity && (this.RestState - this.State).sqrMagnitude <= this.SdtdMinDeltaState * this.SdtdMinDeltaState))
		{
			return;
		}
		this.m_Velocity += Vector3.Scale(this.RestState - this.State, this.Stiffness);
		this.m_Velocity = Vector3.Scale(this.m_Velocity, this.Damping);
		this.m_Velocity = Vector3.ClampMagnitude(this.m_Velocity, this.MaxVelocity);
		if (this.m_Velocity.sqrMagnitude > this.MinVelocity * this.MinVelocity || (this.SdtdStopping && (this.RestState - this.State).sqrMagnitude > this.SdtdMinDeltaState * this.SdtdMinDeltaState))
		{
			this.Move();
			return;
		}
		this.Reset();
	}

	// Token: 0x0600AD67 RID: 44391 RVA: 0x0040B69D File Offset: 0x0040989D
	[PublicizedFrom(EAccessModifier.Private)]
	public void AddForceInternal(Vector3 force)
	{
		force *= this.m_VelocityFadeInCap;
		this.m_Velocity += force;
		this.m_Velocity = Vector3.ClampMagnitude(this.m_Velocity, this.MaxVelocity);
		this.Move();
	}

	// Token: 0x0600AD68 RID: 44392 RVA: 0x0040B6DC File Offset: 0x004098DC
	public void AddForce(Vector3 force)
	{
		if (Time.timeScale < 1f)
		{
			this.AddSoftForce(force, 1f);
			return;
		}
		this.AddForceInternal(force);
	}

	// Token: 0x0600AD69 RID: 44393 RVA: 0x0040B700 File Offset: 0x00409900
	public void AddSoftForce(Vector3 force, float frames)
	{
		force /= Time.timeScale;
		frames = Mathf.Clamp(frames, 1f, 120f);
		this.AddForceInternal(force / frames);
		for (int i = 0; i < Mathf.RoundToInt(frames) - 1; i++)
		{
			this.m_SoftForceFrame[i] += force / frames;
		}
	}

	// Token: 0x0600AD6A RID: 44394 RVA: 0x0040B770 File Offset: 0x00409970
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Move()
	{
		this.State += this.m_Velocity * Time.timeScale;
		this.State.x = Mathf.Clamp(this.State.x, this.MinState.x, this.MaxState.x);
		this.State.y = Mathf.Clamp(this.State.y, this.MinState.y, this.MaxState.y);
		this.State.z = Mathf.Clamp(this.State.z, this.MinState.z, this.MaxState.z);
	}

	// Token: 0x0600AD6B RID: 44395 RVA: 0x0040B831 File Offset: 0x00409A31
	public void Reset()
	{
		this.m_Velocity = Vector3.zero;
		this.State = this.RestState;
	}

	// Token: 0x0600AD6C RID: 44396 RVA: 0x0040B84A File Offset: 0x00409A4A
	public void Stop(bool includeSoftForce = false)
	{
		this.m_Velocity = Vector3.zero;
		if (includeSoftForce)
		{
			this.StopSoftForce();
		}
	}

	// Token: 0x0600AD6D RID: 44397 RVA: 0x0040B860 File Offset: 0x00409A60
	public void StopSoftForce()
	{
		for (int i = 0; i < 120; i++)
		{
			this.m_SoftForceFrame[i] = Vector3.zero;
		}
	}

	// Token: 0x0600AD6E RID: 44398 RVA: 0x0040B88B File Offset: 0x00409A8B
	public void ForceVelocityFadeIn(float seconds)
	{
		this.m_VelocityFadeInLength = seconds;
		this.m_VelocityFadeInEndTime = Time.time + seconds;
		this.m_VelocityFadeInCap = 0f;
	}

	// Token: 0x0400803A RID: 32826
	[PublicizedFrom(EAccessModifier.Protected)]
	public vp_Spring.UpdateMode Mode;

	// Token: 0x0400803B RID: 32827
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool m_AutoUpdate = true;

	// Token: 0x0400803C RID: 32828
	[PublicizedFrom(EAccessModifier.Protected)]
	public vp_Spring.UpdateDelegate m_UpdateFunc;

	// Token: 0x0400803D RID: 32829
	public Vector3 State = Vector3.zero;

	// Token: 0x0400803E RID: 32830
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3 m_Velocity = Vector3.zero;

	// Token: 0x0400803F RID: 32831
	public Vector3 RestState = Vector3.zero;

	// Token: 0x04008040 RID: 32832
	public Vector3 Stiffness = new Vector3(0.5f, 0.5f, 0.5f);

	// Token: 0x04008041 RID: 32833
	public Vector3 Damping = new Vector3(0.75f, 0.75f, 0.75f);

	// Token: 0x04008042 RID: 32834
	[PublicizedFrom(EAccessModifier.Protected)]
	public float m_VelocityFadeInCap = 1f;

	// Token: 0x04008043 RID: 32835
	[PublicizedFrom(EAccessModifier.Protected)]
	public float m_VelocityFadeInEndTime;

	// Token: 0x04008044 RID: 32836
	[PublicizedFrom(EAccessModifier.Protected)]
	public float m_VelocityFadeInLength;

	// Token: 0x04008045 RID: 32837
	[PublicizedFrom(EAccessModifier.Protected)]
	public Vector3[] m_SoftForceFrame = new Vector3[120];

	// Token: 0x04008046 RID: 32838
	public float MaxVelocity = 10000f;

	// Token: 0x04008047 RID: 32839
	public float MinVelocity = 1E-07f;

	// Token: 0x04008048 RID: 32840
	public Vector3 MaxState = new Vector3(10000f, 10000f, 10000f);

	// Token: 0x04008049 RID: 32841
	public Vector3 MinState = new Vector3(-10000f, -10000f, -10000f);

	// Token: 0x0400804A RID: 32842
	public float SdtdMinDeltaState = 0.0001f;

	// Token: 0x0400804C RID: 32844
	[PublicizedFrom(EAccessModifier.Protected)]
	public Transform m_Transform;

	// Token: 0x020015B6 RID: 5558
	public enum UpdateMode
	{
		// Token: 0x0400804E RID: 32846
		Position,
		// Token: 0x0400804F RID: 32847
		PositionAdditiveLocal,
		// Token: 0x04008050 RID: 32848
		PositionAdditiveGlobal,
		// Token: 0x04008051 RID: 32849
		PositionAdditiveSelf,
		// Token: 0x04008052 RID: 32850
		Rotation,
		// Token: 0x04008053 RID: 32851
		RotationAdditiveLocal,
		// Token: 0x04008054 RID: 32852
		RotationAdditiveGlobal,
		// Token: 0x04008055 RID: 32853
		Scale,
		// Token: 0x04008056 RID: 32854
		ScaleAdditiveLocal
	}

	// Token: 0x020015B7 RID: 5559
	// (Invoke) Token: 0x0600AD70 RID: 44400
	[PublicizedFrom(EAccessModifier.Protected)]
	public delegate void UpdateDelegate();
}
