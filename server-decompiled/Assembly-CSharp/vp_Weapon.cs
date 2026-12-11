using System;
using UnityEngine;

// Token: 0x02001646 RID: 5702
public class vp_Weapon : vp_Component
{
	// Token: 0x17001515 RID: 5397
	// (get) Token: 0x0600B29B RID: 45723 RVA: 0x0042C886 File Offset: 0x0042AA86
	// (set) Token: 0x0600B29C RID: 45724 RVA: 0x0042C898 File Offset: 0x0042AA98
	public bool Wielded
	{
		get
		{
			return this.m_Wielded && base.Rendering;
		}
		set
		{
			this.m_Wielded = value;
		}
	}

	// Token: 0x17001516 RID: 5398
	// (get) Token: 0x0600B29D RID: 45725 RVA: 0x0042C8A1 File Offset: 0x0042AAA1
	public vp_PlayerEventHandler Player
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (this.m_Player == null && base.EventHandler != null)
			{
				this.m_Player = (vp_PlayerEventHandler)base.EventHandler;
			}
			return this.m_Player;
		}
	}

	// Token: 0x0600B29E RID: 45726 RVA: 0x0042C8D8 File Offset: 0x0042AAD8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
		this.RotationOffset = base.transform.localEulerAngles;
		this.PositionOffset = base.transform.position;
		base.Transform.localEulerAngles = this.RotationOffset;
		if (base.transform.parent == null)
		{
			Debug.LogError("Error (" + ((this != null) ? this.ToString() : null) + ") Must not be placed in scene root. Disabling self.");
			vp_Utility.Activate(base.gameObject, false);
			return;
		}
		if (base.GetComponent<Collider>() != null)
		{
			base.GetComponent<Collider>().enabled = false;
		}
	}

	// Token: 0x0600B29F RID: 45727 RVA: 0x0042C979 File Offset: 0x0042AB79
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEnable()
	{
		this.RefreshWeaponModel();
		base.OnEnable();
	}

	// Token: 0x0600B2A0 RID: 45728 RVA: 0x0042C987 File Offset: 0x0042AB87
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnDisable()
	{
		this.RefreshWeaponModel();
		this.Activate3rdPersonModel(false);
		base.OnDisable();
	}

	// Token: 0x17001517 RID: 5399
	// (get) Token: 0x0600B2A1 RID: 45729 RVA: 0x0042C99C File Offset: 0x0042AB9C
	// (set) Token: 0x0600B2A2 RID: 45730 RVA: 0x0042C9A4 File Offset: 0x0042ABA4
	public Vector3 RotationSpring2DefaultRotation
	{
		get
		{
			return this.m_RotationSpring2DefaultRotation;
		}
		set
		{
			this.m_RotationSpring2DefaultRotation = value;
		}
	}

	// Token: 0x0600B2A3 RID: 45731 RVA: 0x0042C9B0 File Offset: 0x0042ABB0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		this.m_PositionSpring2 = new vp_Spring(base.transform, vp_Spring.UpdateMode.PositionAdditiveSelf, true);
		this.m_PositionSpring2.MinVelocity = 1E-05f;
		this.m_RotationSpring2 = new vp_Spring(base.transform, vp_Spring.UpdateMode.RotationAdditiveGlobal, true);
		this.m_RotationSpring2.MinVelocity = 1E-05f;
		this.SnapSprings();
		this.Refresh();
		base.CacheRenderers();
	}

	// Token: 0x17001518 RID: 5400
	// (get) Token: 0x0600B2A4 RID: 45732 RVA: 0x0042CA1B File Offset: 0x0042AC1B
	public Vector3 Recoil
	{
		get
		{
			return this.m_RotationSpring2.State;
		}
	}

	// Token: 0x0600B2A5 RID: 45733 RVA: 0x0042CA28 File Offset: 0x0042AC28
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (Time.timeScale == 0f)
		{
			return;
		}
		this.UpdateSprings();
	}

	// Token: 0x0600B2A6 RID: 45734 RVA: 0x0042CA43 File Offset: 0x0042AC43
	public virtual void AddForce2(Vector3 positional, Vector3 angular)
	{
		this.m_PositionSpring2.AddForce(positional);
		this.m_RotationSpring2.AddForce(angular);
	}

	// Token: 0x0600B2A7 RID: 45735 RVA: 0x0042CA5D File Offset: 0x0042AC5D
	public virtual void AddForce2(float xPos, float yPos, float zPos, float xRot, float yRot, float zRot)
	{
		this.AddForce2(new Vector3(xPos, yPos, zPos), new Vector3(xRot, yRot, zRot));
	}

	// Token: 0x0600B2A8 RID: 45736 RVA: 0x0042CA78 File Offset: 0x0042AC78
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void UpdateSprings()
	{
		base.Transform.localPosition = Vector3.up;
		base.Transform.localRotation = Quaternion.identity;
		this.m_PositionSpring2.FixedUpdate();
		this.m_RotationSpring2.FixedUpdate();
	}

	// Token: 0x0600B2A9 RID: 45737 RVA: 0x0042CAB0 File Offset: 0x0042ACB0
	public override void Refresh()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.m_PositionSpring2 != null)
		{
			this.m_PositionSpring2.Stiffness = new Vector3(this.PositionSpring2Stiffness, this.PositionSpring2Stiffness, this.PositionSpring2Stiffness);
			this.m_PositionSpring2.Damping = Vector3.one - new Vector3(this.PositionSpring2Damping, this.PositionSpring2Damping, this.PositionSpring2Damping);
			this.m_PositionSpring2.RestState = Vector3.zero;
		}
		if (this.m_RotationSpring2 != null)
		{
			this.m_RotationSpring2.Stiffness = new Vector3(this.RotationSpring2Stiffness, this.RotationSpring2Stiffness, this.RotationSpring2Stiffness);
			this.m_RotationSpring2.Damping = Vector3.one - new Vector3(this.RotationSpring2Damping, this.RotationSpring2Damping, this.RotationSpring2Damping);
			this.m_RotationSpring2.RestState = this.m_RotationSpring2DefaultRotation;
		}
	}

	// Token: 0x0600B2AA RID: 45738 RVA: 0x0042CB92 File Offset: 0x0042AD92
	public override void Activate()
	{
		base.Activate();
		this.m_Wielded = true;
		base.Rendering = true;
	}

	// Token: 0x0600B2AB RID: 45739 RVA: 0x0042CBA8 File Offset: 0x0042ADA8
	public virtual void SnapSprings()
	{
		if (this.m_PositionSpring2 != null)
		{
			this.m_PositionSpring2.RestState = Vector3.zero;
			this.m_PositionSpring2.State = Vector3.zero;
			this.m_PositionSpring2.Stop(true);
		}
		if (this.m_RotationSpring2 != null)
		{
			this.m_RotationSpring2.RestState = this.m_RotationSpring2DefaultRotation;
			this.m_RotationSpring2.State = this.m_RotationSpring2DefaultRotation;
			this.m_RotationSpring2.Stop(true);
		}
	}

	// Token: 0x0600B2AC RID: 45740 RVA: 0x0042CC1F File Offset: 0x0042AE1F
	public virtual void StopSprings()
	{
		if (this.m_PositionSpring2 != null)
		{
			this.m_PositionSpring2.Stop(true);
		}
		if (this.m_RotationSpring2 != null)
		{
			this.m_RotationSpring2.Stop(true);
		}
	}

	// Token: 0x0600B2AD RID: 45741 RVA: 0x0042CC49 File Offset: 0x0042AE49
	public virtual void Wield(bool isWielding = true)
	{
		this.m_Wielded = isWielding;
		this.Refresh();
		base.StateManager.CombineStates();
	}

	// Token: 0x0600B2AE RID: 45742 RVA: 0x0042CC63 File Offset: 0x0042AE63
	public virtual void RefreshWeaponModel()
	{
		if (this.Player == null)
		{
			return;
		}
		vp_Value<bool> isFirstPerson = this.Player.IsFirstPerson;
	}

	// Token: 0x0600B2AF RID: 45743 RVA: 0x0042CC80 File Offset: 0x0042AE80
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Activate3rdPersonModel(bool active = true)
	{
		if (this.Weapon3rdPersonModel == null)
		{
			return;
		}
		if (active)
		{
			this.Weapon3rdPersonModel.GetComponent<Renderer>().enabled = true;
			vp_Utility.Activate(this.Weapon3rdPersonModel, true);
			return;
		}
		this.Weapon3rdPersonModel.GetComponent<Renderer>().enabled = false;
		vp_Timer.In(0.1f, delegate
		{
			if (this.Weapon3rdPersonModel != null)
			{
				vp_Utility.Activate(this.Weapon3rdPersonModel, false);
			}
		}, this.m_Weapon3rdPersonModelWakeUpTimer);
	}

	// Token: 0x0600B2B0 RID: 45744 RVA: 0x0042CCEA File Offset: 0x0042AEEA
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnStart_Dead()
	{
		if (this.Player.IsFirstPerson.Get())
		{
			return;
		}
		base.Rendering = false;
	}

	// Token: 0x0600B2B1 RID: 45745 RVA: 0x0042CD0B File Offset: 0x0042AF0B
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnStop_Dead()
	{
		if (this.Player.IsFirstPerson.Get())
		{
			return;
		}
		base.Rendering = true;
	}

	// Token: 0x17001519 RID: 5401
	// (get) Token: 0x0600B2B2 RID: 45746 RVA: 0x0042CD2C File Offset: 0x0042AF2C
	public virtual Vector3 OnValue_AimDirection
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return (this.Weapon3rdPersonModel.transform.position - this.Player.LookPoint.Get()).normalized;
		}
	}

	// Token: 0x04008619 RID: 34329
	public GameObject Weapon3rdPersonModel;

	// Token: 0x0400861A RID: 34330
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public GameObject m_WeaponModel;

	// Token: 0x0400861B RID: 34331
	public Vector3 PositionOffset = new Vector3(0.15f, -0.15f, -0.15f);

	// Token: 0x0400861C RID: 34332
	public Vector3 AimingPositionOffset = new Vector3(0f, 0f, 0f);

	// Token: 0x0400861D RID: 34333
	public float PositionSpring2Stiffness = 0.95f;

	// Token: 0x0400861E RID: 34334
	public float PositionSpring2Damping = 0.25f;

	// Token: 0x0400861F RID: 34335
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_Spring m_PositionSpring2;

	// Token: 0x04008620 RID: 34336
	public Vector3 RotationOffset = Vector3.zero;

	// Token: 0x04008621 RID: 34337
	public float RotationSpring2Stiffness = 0.95f;

	// Token: 0x04008622 RID: 34338
	public float RotationSpring2Damping = 0.25f;

	// Token: 0x04008623 RID: 34339
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_Spring m_RotationSpring2;

	// Token: 0x04008624 RID: 34340
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool m_Wielded = true;

	// Token: 0x04008625 RID: 34341
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_Timer.Handle m_Weapon3rdPersonModelWakeUpTimer = new vp_Timer.Handle();

	// Token: 0x04008626 RID: 34342
	public int AnimationType = 1;

	// Token: 0x04008627 RID: 34343
	public int AnimationGrip = 1;

	// Token: 0x04008628 RID: 34344
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_PlayerEventHandler m_Player;

	// Token: 0x04008629 RID: 34345
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Vector3 m_RotationSpring2DefaultRotation = Vector3.zero;

	// Token: 0x02001647 RID: 5703
	public new enum Type
	{
		// Token: 0x0400862B RID: 34347
		Custom,
		// Token: 0x0400862C RID: 34348
		Firearm,
		// Token: 0x0400862D RID: 34349
		Melee,
		// Token: 0x0400862E RID: 34350
		Thrown
	}

	// Token: 0x02001648 RID: 5704
	public enum Grip
	{
		// Token: 0x04008630 RID: 34352
		Custom,
		// Token: 0x04008631 RID: 34353
		OneHanded,
		// Token: 0x04008632 RID: 34354
		TwoHanded
	}
}
