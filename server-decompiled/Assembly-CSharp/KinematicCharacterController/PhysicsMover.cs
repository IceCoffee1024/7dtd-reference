using System;
using UnityEngine;

namespace KinematicCharacterController
{
	// Token: 0x02001DE4 RID: 7652
	[RequireComponent(typeof(Rigidbody))]
	public class PhysicsMover : MonoBehaviour
	{
		// Token: 0x17001CCA RID: 7370
		// (get) Token: 0x0600E196 RID: 57750 RVA: 0x005060AC File Offset: 0x005042AC
		// (set) Token: 0x0600E197 RID: 57751 RVA: 0x005060B4 File Offset: 0x005042B4
		public int IndexInCharacterSystem { get; set; }

		// Token: 0x17001CCB RID: 7371
		// (get) Token: 0x0600E198 RID: 57752 RVA: 0x005060BD File Offset: 0x005042BD
		// (set) Token: 0x0600E199 RID: 57753 RVA: 0x005060C5 File Offset: 0x005042C5
		public Vector3 InitialTickPosition { get; set; }

		// Token: 0x17001CCC RID: 7372
		// (get) Token: 0x0600E19A RID: 57754 RVA: 0x005060CE File Offset: 0x005042CE
		// (set) Token: 0x0600E19B RID: 57755 RVA: 0x005060D6 File Offset: 0x005042D6
		public Quaternion InitialTickRotation { get; set; }

		// Token: 0x17001CCD RID: 7373
		// (get) Token: 0x0600E19C RID: 57756 RVA: 0x005060DF File Offset: 0x005042DF
		// (set) Token: 0x0600E19D RID: 57757 RVA: 0x005060E7 File Offset: 0x005042E7
		public Transform Transform
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001CCE RID: 7374
		// (get) Token: 0x0600E19E RID: 57758 RVA: 0x005060F0 File Offset: 0x005042F0
		// (set) Token: 0x0600E19F RID: 57759 RVA: 0x005060F8 File Offset: 0x005042F8
		public Vector3 InitialSimulationPosition
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001CCF RID: 7375
		// (get) Token: 0x0600E1A0 RID: 57760 RVA: 0x00506101 File Offset: 0x00504301
		// (set) Token: 0x0600E1A1 RID: 57761 RVA: 0x00506109 File Offset: 0x00504309
		public Quaternion InitialSimulationRotation
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x17001CD0 RID: 7376
		// (get) Token: 0x0600E1A2 RID: 57762 RVA: 0x00506112 File Offset: 0x00504312
		// (set) Token: 0x0600E1A3 RID: 57763 RVA: 0x0050611A File Offset: 0x0050431A
		public Vector3 TransientPosition
		{
			get
			{
				return this._internalTransientPosition;
			}
			[PublicizedFrom(EAccessModifier.Private)]
			set
			{
				this._internalTransientPosition = value;
			}
		}

		// Token: 0x17001CD1 RID: 7377
		// (get) Token: 0x0600E1A4 RID: 57764 RVA: 0x00506123 File Offset: 0x00504323
		// (set) Token: 0x0600E1A5 RID: 57765 RVA: 0x0050612B File Offset: 0x0050432B
		public Quaternion TransientRotation
		{
			get
			{
				return this._internalTransientRotation;
			}
			[PublicizedFrom(EAccessModifier.Private)]
			set
			{
				this._internalTransientRotation = value;
			}
		}

		// Token: 0x0600E1A6 RID: 57766 RVA: 0x00506134 File Offset: 0x00504334
		[PublicizedFrom(EAccessModifier.Private)]
		public void Reset()
		{
			this.ValidateData();
		}

		// Token: 0x0600E1A7 RID: 57767 RVA: 0x00506134 File Offset: 0x00504334
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnValidate()
		{
			this.ValidateData();
		}

		// Token: 0x0600E1A8 RID: 57768 RVA: 0x0050613C File Offset: 0x0050433C
		public void ValidateData()
		{
			this.Rigidbody = base.gameObject.GetComponent<Rigidbody>();
			this.Rigidbody.centerOfMass = Vector3.zero;
			this.Rigidbody.useGravity = false;
			this.Rigidbody.drag = 0f;
			this.Rigidbody.angularDrag = 0f;
			this.Rigidbody.maxAngularVelocity = float.PositiveInfinity;
			this.Rigidbody.maxDepenetrationVelocity = float.PositiveInfinity;
			this.Rigidbody.collisionDetectionMode = CollisionDetectionMode.Discrete;
			this.Rigidbody.isKinematic = true;
			this.Rigidbody.constraints = RigidbodyConstraints.None;
			this.Rigidbody.interpolation = RigidbodyInterpolation.None;
		}

		// Token: 0x0600E1A9 RID: 57769 RVA: 0x005061E6 File Offset: 0x005043E6
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnEnable()
		{
			KinematicCharacterSystem.EnsureCreation();
			KinematicCharacterSystem.RegisterPhysicsMover(this);
		}

		// Token: 0x0600E1AA RID: 57770 RVA: 0x005061F3 File Offset: 0x005043F3
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnDisable()
		{
			KinematicCharacterSystem.UnregisterPhysicsMover(this);
		}

		// Token: 0x0600E1AB RID: 57771 RVA: 0x005061FC File Offset: 0x005043FC
		[PublicizedFrom(EAccessModifier.Private)]
		public void Awake()
		{
			this.Transform = base.transform;
			this.ValidateData();
			this.TransientPosition = this.Rigidbody.position;
			this.TransientRotation = this.Rigidbody.rotation;
			this.InitialSimulationPosition = this.Rigidbody.position;
			this.InitialSimulationRotation = this.Rigidbody.rotation;
		}

		// Token: 0x0600E1AC RID: 57772 RVA: 0x0050625F File Offset: 0x0050445F
		public void SetPosition(Vector3 position)
		{
			this.Transform.position = position;
			this.Rigidbody.position = position;
			this.InitialSimulationPosition = position;
			this.TransientPosition = position;
		}

		// Token: 0x0600E1AD RID: 57773 RVA: 0x00506287 File Offset: 0x00504487
		public void SetRotation(Quaternion rotation)
		{
			this.Transform.rotation = rotation;
			this.Rigidbody.rotation = rotation;
			this.InitialSimulationRotation = rotation;
			this.TransientRotation = rotation;
		}

		// Token: 0x0600E1AE RID: 57774 RVA: 0x005062B0 File Offset: 0x005044B0
		public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
		{
			this.Transform.SetPositionAndRotation(position, rotation);
			this.Rigidbody.position = position;
			this.Rigidbody.rotation = rotation;
			this.InitialSimulationPosition = position;
			this.InitialSimulationRotation = rotation;
			this.TransientPosition = position;
			this.TransientRotation = rotation;
		}

		// Token: 0x0600E1AF RID: 57775 RVA: 0x00506300 File Offset: 0x00504500
		public void VelocityUpdate(float deltaTime)
		{
			this.InitialSimulationPosition = this.TransientPosition;
			this.InitialSimulationRotation = this.TransientRotation;
			this.MoverController.UpdateMovement(out this._internalTransientPosition, out this._internalTransientRotation, deltaTime);
			if (deltaTime > 0f)
			{
				this.Rigidbody.velocity = (this.TransientPosition - this.InitialSimulationPosition) / deltaTime;
				Quaternion quaternion = this.TransientRotation * Quaternion.Inverse(this.InitialSimulationRotation);
				this.Rigidbody.angularVelocity = 0.017453292f * quaternion.eulerAngles / deltaTime;
			}
		}

		// Token: 0x0400AAEC RID: 43756
		[ReadOnly]
		public Rigidbody Rigidbody;

		// Token: 0x0400AAED RID: 43757
		[NonSerialized]
		public IMoverController MoverController;

		// Token: 0x0400AAF4 RID: 43764
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public Vector3 _internalTransientPosition;

		// Token: 0x0400AAF5 RID: 43765
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public Quaternion _internalTransientRotation;
	}
}
