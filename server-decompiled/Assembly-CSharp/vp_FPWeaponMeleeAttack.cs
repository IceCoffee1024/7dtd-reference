using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001638 RID: 5688
public class vp_FPWeaponMeleeAttack : vp_Component
{
	// Token: 0x170014E3 RID: 5347
	// (get) Token: 0x0600B1D5 RID: 45525 RVA: 0x00427A48 File Offset: 0x00425C48
	public vp_FPPlayerEventHandler Player
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			if (this.m_Player == null && base.EventHandler != null)
			{
				this.m_Player = (vp_FPPlayerEventHandler)base.EventHandler;
			}
			return this.m_Player;
		}
	}

	// Token: 0x0600B1D6 RID: 45526 RVA: 0x00427A80 File Offset: 0x00425C80
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		this.m_Controller = (vp_FPController)base.Root.GetComponent(typeof(vp_FPController));
		this.m_Camera = (vp_FPCamera)base.Root.GetComponentInChildren(typeof(vp_FPCamera));
		this.m_Weapon = (vp_FPWeapon)base.Transform.GetComponent(typeof(vp_FPWeapon));
	}

	// Token: 0x0600B1D7 RID: 45527 RVA: 0x00427AF3 File Offset: 0x00425CF3
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Update()
	{
		base.Update();
		this.UpdateAttack();
	}

	// Token: 0x0600B1D8 RID: 45528 RVA: 0x00427B04 File Offset: 0x00425D04
	[PublicizedFrom(EAccessModifier.Protected)]
	public void UpdateAttack()
	{
		if (!this.Player.Attack.Active)
		{
			return;
		}
		if (this.Player.SetWeapon.Active)
		{
			return;
		}
		if (this.m_Weapon == null)
		{
			return;
		}
		if (!this.m_Weapon.Wielded)
		{
			return;
		}
		if (Time.time < this.m_NextAllowedSwingTime)
		{
			return;
		}
		this.m_NextAllowedSwingTime = Time.time + this.SwingRate;
		if (this.AttackPickRandomState)
		{
			this.PickAttack();
		}
		this.m_Weapon.SetState(this.WeaponStatePull, true, false, false);
		this.m_Weapon.Refresh();
		vp_Timer.In(this.SwingDelay, delegate
		{
			if (this.SoundSwing.Count > 0)
			{
				base.Audio.pitch = global::UnityEngine.Random.Range(this.SoundSwingPitch.x, this.SoundSwingPitch.y) * Time.timeScale;
				base.Audio.clip = (AudioClip)this.SoundSwing[global::UnityEngine.Random.Range(0, this.SoundSwing.Count)];
				base.Audio.Play();
			}
			this.m_Weapon.SetState(this.WeaponStatePull, false, false, false);
			this.m_Weapon.SetState(this.WeaponStateSwing, true, false, false);
			this.m_Weapon.Refresh();
			this.m_Weapon.AddSoftForce(this.SwingPositionSoftForce, this.SwingRotationSoftForce, this.SwingSoftForceFrames);
			vp_Timer.In(this.ImpactTime, delegate
			{
				RaycastHit raycastHit;
				Physics.SphereCast(new Ray(new Vector3(this.m_Controller.Transform.position.x, this.m_Camera.Transform.position.y, this.m_Controller.Transform.position.z), this.m_Camera.Transform.forward), this.DamageRadius, out raycastHit, this.DamageRange, -538750989);
				if (raycastHit.collider != null)
				{
					this.SpawnImpactFX(raycastHit);
					this.ApplyDamage(raycastHit);
					this.ApplyRecoil();
					return;
				}
				vp_Timer.In(this.SwingDuration - this.ImpactTime, delegate
				{
					this.m_Weapon.StopSprings();
					this.Reset();
				}, this.SwingDurationTimer);
			}, this.ImpactTimer);
		}, this.SwingDelayTimer);
	}

	// Token: 0x0600B1D9 RID: 45529 RVA: 0x00427BC0 File Offset: 0x00425DC0
	[PublicizedFrom(EAccessModifier.Private)]
	public void PickAttack()
	{
		int num = this.States.Count - 1;
		do
		{
			num = global::UnityEngine.Random.Range(0, this.States.Count - 1);
		}
		while (this.States.Count > 1 && num == this.m_AttackCurrent && global::UnityEngine.Random.value < 0.5f);
		this.m_AttackCurrent = num;
		base.SetState(this.States[this.m_AttackCurrent].Name, true, false, false);
	}

	// Token: 0x0600B1DA RID: 45530 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void Attack()
	{
	}

	// Token: 0x0600B1DB RID: 45531 RVA: 0x00427C38 File Offset: 0x00425E38
	[PublicizedFrom(EAccessModifier.Private)]
	public void SpawnImpactFX(RaycastHit hit)
	{
		Quaternion quaternion = Quaternion.LookRotation(hit.normal);
		if (this.m_DustPrefab != null)
		{
			vp_Utility.Instantiate(this.m_DustPrefab, hit.point, quaternion);
		}
		if (this.m_SparkPrefab != null && global::UnityEngine.Random.value < this.SparkFactor)
		{
			vp_Utility.Instantiate(this.m_SparkPrefab, hit.point, quaternion);
		}
		if (this.m_DebrisPrefab != null)
		{
			vp_Utility.Instantiate(this.m_DebrisPrefab, hit.point, quaternion);
		}
		if (this.SoundImpact.Count > 0)
		{
			base.Audio.pitch = global::UnityEngine.Random.Range(this.SoundImpactPitch.x, this.SoundImpactPitch.y) * Time.timeScale;
			base.Audio.PlayOneShot((AudioClip)this.SoundImpact[global::UnityEngine.Random.Range(0, this.SoundImpact.Count)]);
		}
	}

	// Token: 0x0600B1DC RID: 45532 RVA: 0x00427D2C File Offset: 0x00425F2C
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplyDamage(RaycastHit hit)
	{
		hit.collider.SendMessage(this.DamageMethodName, this.Damage, SendMessageOptions.DontRequireReceiver);
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (attachedRigidbody != null && !attachedRigidbody.isKinematic)
		{
			attachedRigidbody.AddForceAtPosition(this.m_Camera.Transform.forward * this.DamageForce / Time.timeScale / vp_TimeUtility.AdjustedTimeScale, hit.point);
		}
	}

	// Token: 0x0600B1DD RID: 45533 RVA: 0x00427DB4 File Offset: 0x00425FB4
	[PublicizedFrom(EAccessModifier.Private)]
	public void ApplyRecoil()
	{
		this.m_Weapon.StopSprings();
		this.m_Weapon.AddForce(this.ImpactPositionSpringRecoil, this.ImpactRotationSpringRecoil);
		this.m_Weapon.AddForce2(this.ImpactPositionSpring2Recoil, this.ImpactRotationSpring2Recoil);
		this.Reset();
	}

	// Token: 0x0600B1DE RID: 45534 RVA: 0x00427E00 File Offset: 0x00426000
	[PublicizedFrom(EAccessModifier.Private)]
	public void Reset()
	{
		vp_Timer.In(0.05f, delegate
		{
			if (this.m_Weapon != null)
			{
				this.m_Weapon.SetState(this.WeaponStatePull, false, false, false);
				this.m_Weapon.SetState(this.WeaponStateSwing, false, false, false);
				this.m_Weapon.Refresh();
				if (this.AttackPickRandomState)
				{
					base.ResetState();
				}
			}
		}, this.ResetTimer);
	}

	// Token: 0x0400850D RID: 34061
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPWeapon m_Weapon;

	// Token: 0x0400850E RID: 34062
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPController m_Controller;

	// Token: 0x0400850F RID: 34063
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPCamera m_Camera;

	// Token: 0x04008510 RID: 34064
	public string WeaponStatePull = "Pull";

	// Token: 0x04008511 RID: 34065
	public string WeaponStateSwing = "Swing";

	// Token: 0x04008512 RID: 34066
	public float SwingDelay = 0.5f;

	// Token: 0x04008513 RID: 34067
	public float SwingDuration = 0.5f;

	// Token: 0x04008514 RID: 34068
	public float SwingRate = 1f;

	// Token: 0x04008515 RID: 34069
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public float m_NextAllowedSwingTime;

	// Token: 0x04008516 RID: 34070
	public int SwingSoftForceFrames = 50;

	// Token: 0x04008517 RID: 34071
	public Vector3 SwingPositionSoftForce = new Vector3(-0.5f, -0.1f, 0.3f);

	// Token: 0x04008518 RID: 34072
	public Vector3 SwingRotationSoftForce = new Vector3(50f, -25f, 0f);

	// Token: 0x04008519 RID: 34073
	public float ImpactTime = 0.11f;

	// Token: 0x0400851A RID: 34074
	public Vector3 ImpactPositionSpringRecoil = new Vector3(0.01f, 0.03f, -0.05f);

	// Token: 0x0400851B RID: 34075
	public Vector3 ImpactPositionSpring2Recoil = Vector3.zero;

	// Token: 0x0400851C RID: 34076
	public Vector3 ImpactRotationSpringRecoil = Vector3.zero;

	// Token: 0x0400851D RID: 34077
	public Vector3 ImpactRotationSpring2Recoil = new Vector3(0f, 0f, 10f);

	// Token: 0x0400851E RID: 34078
	public string DamageMethodName = "Damage";

	// Token: 0x0400851F RID: 34079
	public float Damage = 5f;

	// Token: 0x04008520 RID: 34080
	public float DamageRadius = 0.3f;

	// Token: 0x04008521 RID: 34081
	public float DamageRange = 2f;

	// Token: 0x04008522 RID: 34082
	public float DamageForce = 1000f;

	// Token: 0x04008523 RID: 34083
	public bool AttackPickRandomState = true;

	// Token: 0x04008524 RID: 34084
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public int m_AttackCurrent;

	// Token: 0x04008525 RID: 34085
	public float SparkFactor = 0.1f;

	// Token: 0x04008526 RID: 34086
	public GameObject m_DustPrefab;

	// Token: 0x04008527 RID: 34087
	public GameObject m_SparkPrefab;

	// Token: 0x04008528 RID: 34088
	public GameObject m_DebrisPrefab;

	// Token: 0x04008529 RID: 34089
	public List<global::UnityEngine.Object> SoundSwing = new List<global::UnityEngine.Object>();

	// Token: 0x0400852A RID: 34090
	public List<global::UnityEngine.Object> SoundImpact = new List<global::UnityEngine.Object>();

	// Token: 0x0400852B RID: 34091
	public Vector2 SoundSwingPitch = new Vector2(0.5f, 1.5f);

	// Token: 0x0400852C RID: 34092
	public Vector2 SoundImpactPitch = new Vector2(1f, 1.5f);

	// Token: 0x0400852D RID: 34093
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_Timer.Handle SwingDelayTimer = new vp_Timer.Handle();

	// Token: 0x0400852E RID: 34094
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_Timer.Handle ImpactTimer = new vp_Timer.Handle();

	// Token: 0x0400852F RID: 34095
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_Timer.Handle SwingDurationTimer = new vp_Timer.Handle();

	// Token: 0x04008530 RID: 34096
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_Timer.Handle ResetTimer = new vp_Timer.Handle();

	// Token: 0x04008531 RID: 34097
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_FPPlayerEventHandler m_Player;
}
