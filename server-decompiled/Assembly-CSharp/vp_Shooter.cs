using System;
using UnityEngine;

// Token: 0x020015EA RID: 5610
[RequireComponent(typeof(AudioSource))]
public class vp_Shooter : vp_Component
{
	// Token: 0x17001470 RID: 5232
	// (get) Token: 0x0600AF14 RID: 44820 RVA: 0x00416131 File Offset: 0x00414331
	public GameObject ProjectileSpawnPoint
	{
		get
		{
			return this.m_ProjectileSpawnPoint;
		}
	}

	// Token: 0x17001471 RID: 5233
	// (get) Token: 0x0600AF15 RID: 44821 RVA: 0x0041613C File Offset: 0x0041433C
	public GameObject MuzzleFlash
	{
		get
		{
			if (this.m_MuzzleFlash == null && this.MuzzleFlashPrefab != null && this.ProjectileSpawnPoint != null)
			{
				this.m_MuzzleFlash = (GameObject)vp_Utility.Instantiate(this.MuzzleFlashPrefab, this.ProjectileSpawnPoint.transform.position, this.ProjectileSpawnPoint.transform.rotation);
				this.m_MuzzleFlash.name = base.transform.name + "MuzzleFlash";
				this.m_MuzzleFlash.transform.parent = this.ProjectileSpawnPoint.transform;
			}
			return this.m_MuzzleFlash;
		}
	}

	// Token: 0x0600AF16 RID: 44822 RVA: 0x004161F0 File Offset: 0x004143F0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
		if (this.m_ProjectileSpawnPoint == null)
		{
			this.m_ProjectileSpawnPoint = base.gameObject;
		}
		this.m_ProjectileDefaultSpawnpoint = this.m_ProjectileSpawnPoint;
		if (this.GetFirePosition == null)
		{
			this.GetFirePosition = () => this.FirePosition;
		}
		if (this.GetFireRotation == null)
		{
			this.GetFireRotation = () => this.m_ProjectileSpawnPoint.transform.rotation;
		}
		if (this.GetFireSeed == null)
		{
			this.GetFireSeed = () => global::UnityEngine.Random.Range(0, 100);
		}
		this.m_CharacterController = this.m_ProjectileSpawnPoint.transform.root.GetComponentInChildren<CharacterController>();
		this.m_NextAllowedFireTime = Time.time;
		this.ProjectileSpawnDelay = Mathf.Min(this.ProjectileSpawnDelay, this.ProjectileFiringRate - 0.1f);
	}

	// Token: 0x0600AF17 RID: 44823 RVA: 0x004162CD File Offset: 0x004144CD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Start()
	{
		base.Start();
		base.Audio.playOnAwake = false;
		base.Audio.dopplerLevel = 0f;
		base.RefreshDefaultState();
		this.Refresh();
	}

	// Token: 0x0600AF18 RID: 44824 RVA: 0x004162FD File Offset: 0x004144FD
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void LateUpdate()
	{
		this.FirePosition = this.m_ProjectileSpawnPoint.transform.position;
	}

	// Token: 0x0600AF19 RID: 44825 RVA: 0x00416315 File Offset: 0x00414515
	public virtual bool CanFire()
	{
		return Time.time >= this.m_NextAllowedFireTime;
	}

	// Token: 0x0600AF1A RID: 44826 RVA: 0x00416327 File Offset: 0x00414527
	public virtual bool TryFire()
	{
		if (Time.time < this.m_NextAllowedFireTime)
		{
			return false;
		}
		this.Fire();
		return true;
	}

	// Token: 0x0600AF1B RID: 44827 RVA: 0x00416340 File Offset: 0x00414540
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Fire()
	{
		this.m_NextAllowedFireTime = Time.time + this.ProjectileFiringRate;
		if (this.SoundFireDelay == 0f)
		{
			this.PlayFireSound();
		}
		else
		{
			vp_Timer.In(this.SoundFireDelay, new vp_Timer.Callback(this.PlayFireSound), null);
		}
		if (this.ProjectileSpawnDelay == 0f)
		{
			this.SpawnProjectiles();
		}
		else
		{
			vp_Timer.In(this.ProjectileSpawnDelay, delegate
			{
				this.SpawnProjectiles();
			}, null);
		}
		if (this.ShellEjectDelay == 0f)
		{
			this.EjectShell();
		}
		else
		{
			vp_Timer.In(this.ShellEjectDelay, new vp_Timer.Callback(this.EjectShell), null);
		}
		if (this.MuzzleFlashDelay == 0f)
		{
			this.ShowMuzzleFlash();
			return;
		}
		vp_Timer.In(this.MuzzleFlashDelay, new vp_Timer.Callback(this.ShowMuzzleFlash), null);
	}

	// Token: 0x0600AF1C RID: 44828 RVA: 0x00416418 File Offset: 0x00414618
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void PlayFireSound()
	{
		if (base.Audio == null)
		{
			return;
		}
		base.Audio.pitch = global::UnityEngine.Random.Range(this.SoundFirePitch.x, this.SoundFirePitch.y) * Time.timeScale;
		base.Audio.clip = this.SoundFire;
		base.Audio.Play();
	}

	// Token: 0x0600AF1D RID: 44829 RVA: 0x0041647C File Offset: 0x0041467C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SpawnProjectiles()
	{
		if (this.ProjectilePrefab == null)
		{
			return;
		}
		if (this.m_SendFireEventToNetworkFunc != null)
		{
			this.m_SendFireEventToNetworkFunc();
		}
		this.m_CurrentFirePosition = this.GetFirePosition();
		this.m_CurrentFireRotation = this.GetFireRotation();
		this.m_CurrentFireSeed = this.GetFireSeed();
		for (int i = 0; i < this.ProjectileCount; i++)
		{
			GameObject gameObject = (GameObject)vp_Utility.Instantiate(this.ProjectilePrefab, this.m_CurrentFirePosition, this.m_CurrentFireRotation);
			gameObject.SendMessage("SetSource", this.ProjectileSourceIsRoot ? base.Root : base.Transform, SendMessageOptions.DontRequireReceiver);
			gameObject.transform.localScale = new Vector3(this.ProjectileScale, this.ProjectileScale, this.ProjectileScale);
			this.SetSpread(this.m_CurrentFireSeed * (i + 1), gameObject.transform);
		}
	}

	// Token: 0x0600AF1E RID: 44830 RVA: 0x0041656C File Offset: 0x0041476C
	public void SetSpread(int seed, Transform target)
	{
		global::UnityEngine.Random.InitState(seed);
		target.Rotate(0f, 0f, (float)global::UnityEngine.Random.Range(0, 360));
		target.Rotate(0f, global::UnityEngine.Random.Range(-this.ProjectileSpread, this.ProjectileSpread), 0f);
	}

	// Token: 0x0600AF1F RID: 44831 RVA: 0x004165C0 File Offset: 0x004147C0
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void ShowMuzzleFlash()
	{
		if (this.MuzzleFlash == null)
		{
			return;
		}
		if (this.m_MuzzleFlashSpawnPoint != null && this.ProjectileSpawnPoint != null)
		{
			this.MuzzleFlash.transform.position = this.m_MuzzleFlashSpawnPoint.transform.position;
			this.MuzzleFlash.transform.rotation = this.ProjectileSpawnPoint.transform.rotation;
		}
		this.MuzzleFlash.SendMessage("Shoot", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x0600AF20 RID: 44832 RVA: 0x0041664C File Offset: 0x0041484C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void EjectShell()
	{
		if (this.ShellPrefab == null)
		{
			return;
		}
		GameObject gameObject = (GameObject)vp_Utility.Instantiate(this.ShellPrefab, (this.m_ShellEjectSpawnPoint == null) ? (this.FirePosition + this.m_ProjectileSpawnPoint.transform.TransformDirection(this.ShellEjectPosition)) : this.m_ShellEjectSpawnPoint.transform.position, this.m_ProjectileSpawnPoint.transform.rotation);
		gameObject.transform.localScale = new Vector3(this.ShellScale, this.ShellScale, this.ShellScale);
		vp_Layer.Set(gameObject.gameObject, 29, false);
		if (gameObject.GetComponent<Rigidbody>())
		{
			Vector3 vector = ((this.m_ShellEjectSpawnPoint == null) ? (base.transform.TransformDirection(this.ShellEjectDirection).normalized * this.ShellEjectVelocity) : (this.m_ShellEjectSpawnPoint.transform.forward.normalized * this.ShellEjectVelocity));
			gameObject.GetComponent<Rigidbody>().AddForce(vector, ForceMode.Impulse);
		}
		if (this.m_CharacterController)
		{
			Vector3 velocity = this.m_CharacterController.velocity;
			gameObject.GetComponent<Rigidbody>().AddForce(velocity, ForceMode.VelocityChange);
		}
		if (this.ShellEjectSpin > 0f)
		{
			if (global::UnityEngine.Random.value > 0.5f)
			{
				gameObject.GetComponent<Rigidbody>().AddRelativeTorque(-global::UnityEngine.Random.rotation.eulerAngles * this.ShellEjectSpin);
				return;
			}
			gameObject.GetComponent<Rigidbody>().AddRelativeTorque(global::UnityEngine.Random.rotation.eulerAngles * this.ShellEjectSpin);
		}
	}

	// Token: 0x0600AF21 RID: 44833 RVA: 0x004167FB File Offset: 0x004149FB
	public virtual void DisableFiring(float seconds = 10000000f)
	{
		this.m_NextAllowedFireTime = Time.time + seconds;
	}

	// Token: 0x0600AF22 RID: 44834 RVA: 0x0041680A File Offset: 0x00414A0A
	public virtual void EnableFiring()
	{
		this.m_NextAllowedFireTime = Time.time;
	}

	// Token: 0x0600AF23 RID: 44835 RVA: 0x00416818 File Offset: 0x00414A18
	public override void Refresh()
	{
		if (this.MuzzleFlash != null)
		{
			if (this.m_MuzzleFlashSpawnPoint == null)
			{
				if (this.ProjectileSpawnPoint == this.m_ProjectileDefaultSpawnpoint)
				{
					this.m_MuzzleFlashSpawnPoint = vp_Utility.GetTransformByNameInChildren(this.ProjectileSpawnPoint.transform, "muzzle", false, false);
				}
				else
				{
					this.m_MuzzleFlashSpawnPoint = vp_Utility.GetTransformByNameInChildren(base.Transform, "muzzle", false, false);
				}
			}
			if (this.m_MuzzleFlashSpawnPoint != null)
			{
				if (this.ProjectileSpawnPoint == this.m_ProjectileDefaultSpawnpoint)
				{
					this.m_MuzzleFlash.transform.parent = this.ProjectileSpawnPoint.transform.parent.parent.parent;
				}
				else
				{
					this.m_MuzzleFlash.transform.parent = this.ProjectileSpawnPoint.transform;
				}
			}
			else
			{
				this.m_MuzzleFlash.transform.parent = this.ProjectileSpawnPoint.transform;
				this.MuzzleFlash.transform.localPosition = this.MuzzleFlashPosition;
				this.MuzzleFlash.transform.rotation = this.ProjectileSpawnPoint.transform.rotation;
			}
			this.MuzzleFlash.transform.localScale = this.MuzzleFlashScale;
			this.MuzzleFlash.SendMessage("SetFadeSpeed", this.MuzzleFlashFadeSpeed, SendMessageOptions.DontRequireReceiver);
		}
		if (this.ShellPrefab != null && this.m_ShellEjectSpawnPoint == null && this.ProjectileSpawnPoint != null)
		{
			if (this.ProjectileSpawnPoint == this.m_ProjectileDefaultSpawnpoint)
			{
				this.m_ShellEjectSpawnPoint = vp_Utility.GetTransformByNameInChildren(this.ProjectileSpawnPoint.transform, "shell", false, false);
				return;
			}
			this.m_ShellEjectSpawnPoint = vp_Utility.GetTransformByNameInChildren(base.Transform, "shell", false, false);
		}
	}

	// Token: 0x0600AF24 RID: 44836 RVA: 0x004169EE File Offset: 0x00414BEE
	public override void Activate()
	{
		base.Activate();
		if (this.MuzzleFlash != null)
		{
			vp_Utility.Activate(this.MuzzleFlash, true);
		}
	}

	// Token: 0x0600AF25 RID: 44837 RVA: 0x00416A10 File Offset: 0x00414C10
	public override void Deactivate()
	{
		base.Deactivate();
		if (this.MuzzleFlash != null)
		{
			vp_Utility.Activate(this.MuzzleFlash, false);
		}
	}

	// Token: 0x0600AF26 RID: 44838 RVA: 0x00416A34 File Offset: 0x00414C34
	[PublicizedFrom(EAccessModifier.Protected)]
	public void DrawProjectileDebugInfo(int projectileIndex)
	{
		GameObject gameObject = vp_3DUtility.DebugPointer(null);
		gameObject.transform.rotation = this.GetFireRotation();
		gameObject.transform.position = this.GetFirePosition();
		GameObject gameObject2 = vp_3DUtility.DebugBall(null);
		RaycastHit raycastHit;
		if (Physics.Linecast(gameObject.transform.position, gameObject.transform.position + gameObject.transform.forward * 1000f, out raycastHit, 1084850184) && !raycastHit.collider.isTrigger && base.Root.InverseTransformPoint(raycastHit.point).z > 0f)
		{
			gameObject2.transform.position = raycastHit.point;
		}
	}

	// Token: 0x04008244 RID: 33348
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public CharacterController m_CharacterController;

	// Token: 0x04008245 RID: 33349
	public GameObject m_ProjectileSpawnPoint;

	// Token: 0x04008246 RID: 33350
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public GameObject m_ProjectileDefaultSpawnpoint;

	// Token: 0x04008247 RID: 33351
	public GameObject ProjectilePrefab;

	// Token: 0x04008248 RID: 33352
	public float ProjectileScale = 1f;

	// Token: 0x04008249 RID: 33353
	public float ProjectileFiringRate = 0.3f;

	// Token: 0x0400824A RID: 33354
	public float ProjectileSpawnDelay;

	// Token: 0x0400824B RID: 33355
	public int ProjectileCount = 1;

	// Token: 0x0400824C RID: 33356
	public float ProjectileSpread;

	// Token: 0x0400824D RID: 33357
	public bool ProjectileSourceIsRoot = true;

	// Token: 0x0400824E RID: 33358
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public float m_NextAllowedFireTime;

	// Token: 0x0400824F RID: 33359
	public Vector3 MuzzleFlashPosition = Vector3.zero;

	// Token: 0x04008250 RID: 33360
	public Vector3 MuzzleFlashScale = Vector3.one;

	// Token: 0x04008251 RID: 33361
	public float MuzzleFlashFadeSpeed = 0.075f;

	// Token: 0x04008252 RID: 33362
	public GameObject MuzzleFlashPrefab;

	// Token: 0x04008253 RID: 33363
	public float MuzzleFlashDelay;

	// Token: 0x04008254 RID: 33364
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public GameObject m_MuzzleFlash;

	// Token: 0x04008255 RID: 33365
	public Transform m_MuzzleFlashSpawnPoint;

	// Token: 0x04008256 RID: 33366
	public GameObject ShellPrefab;

	// Token: 0x04008257 RID: 33367
	public float ShellScale = 1f;

	// Token: 0x04008258 RID: 33368
	public Vector3 ShellEjectDirection = new Vector3(1f, 1f, 1f);

	// Token: 0x04008259 RID: 33369
	public Vector3 ShellEjectPosition = new Vector3(1f, 0f, 1f);

	// Token: 0x0400825A RID: 33370
	public float ShellEjectVelocity = 0.2f;

	// Token: 0x0400825B RID: 33371
	public float ShellEjectDelay;

	// Token: 0x0400825C RID: 33372
	public float ShellEjectSpin;

	// Token: 0x0400825D RID: 33373
	public Transform m_ShellEjectSpawnPoint;

	// Token: 0x0400825E RID: 33374
	public AudioClip SoundFire;

	// Token: 0x0400825F RID: 33375
	public float SoundFireDelay;

	// Token: 0x04008260 RID: 33376
	public Vector2 SoundFirePitch = new Vector2(1f, 1f);

	// Token: 0x04008261 RID: 33377
	public vp_Shooter.NetworkFunc m_SendFireEventToNetworkFunc;

	// Token: 0x04008262 RID: 33378
	public vp_Shooter.FirePositionFunc GetFirePosition;

	// Token: 0x04008263 RID: 33379
	public vp_Shooter.FireRotationFunc GetFireRotation;

	// Token: 0x04008264 RID: 33380
	public vp_Shooter.FireSeedFunc GetFireSeed;

	// Token: 0x04008265 RID: 33381
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Vector3 m_CurrentFirePosition = Vector3.zero;

	// Token: 0x04008266 RID: 33382
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public Quaternion m_CurrentFireRotation = Quaternion.identity;

	// Token: 0x04008267 RID: 33383
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public int m_CurrentFireSeed;

	// Token: 0x04008268 RID: 33384
	public Vector3 FirePosition = Vector3.zero;

	// Token: 0x020015EB RID: 5611
	// (Invoke) Token: 0x0600AF2C RID: 44844
	public delegate void NetworkFunc();

	// Token: 0x020015EC RID: 5612
	// (Invoke) Token: 0x0600AF30 RID: 44848
	public delegate Vector3 FirePositionFunc();

	// Token: 0x020015ED RID: 5613
	// (Invoke) Token: 0x0600AF34 RID: 44852
	public delegate Quaternion FireRotationFunc();

	// Token: 0x020015EE RID: 5614
	// (Invoke) Token: 0x0600AF38 RID: 44856
	public delegate int FireSeedFunc();
}
