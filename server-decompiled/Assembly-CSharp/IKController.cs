using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations.Rigging;

// Token: 0x020000E8 RID: 232
public class IKController : MonoBehaviour
{
	// Token: 0x060005D5 RID: 1493 RVA: 0x00029E60 File Offset: 0x00028060
	public unsafe void Start()
	{
		this.animator = base.GetComponent<Animator>();
		Transform transform = base.transform.Find("IKRig");
		if (transform)
		{
			this.rig = transform.GetComponent<Rig>();
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				TwoBoneIKConstraint component = transform.GetChild(i).GetComponent<TwoBoneIKConstraint>();
				if (component)
				{
					TwoBoneIKConstraintData twoBoneIKConstraintData = *component.data;
					Transform target = twoBoneIKConstraintData.target;
					if (target)
					{
						int num = this.NameToIndex(target.name);
						if (num >= 0)
						{
							IKController.Constraint constraint;
							constraint.tbConstraint = component;
							constraint.originalWeight = component.weight;
							constraint.originalTargetT = target;
							this.rigConstraints[num] = constraint;
						}
					}
				}
			}
			this.ModifyRig();
		}
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00029F30 File Offset: 0x00028130
	[PublicizedFrom(EAccessModifier.Private)]
	public int NameToIndex(string name)
	{
		for (int i = 0; i < IKController.IKNames.Length; i++)
		{
			if (name == IKController.IKNames[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060005D7 RID: 1495 RVA: 0x00029F61 File Offset: 0x00028161
	public void SetTargets(List<IKController.Target> _targets)
	{
		this.targets = _targets;
	}

	// Token: 0x060005D8 RID: 1496 RVA: 0x00029F6A File Offset: 0x0002816A
	public void Cleanup()
	{
		this.targets = null;
		if (this.rig)
		{
			this.ModifyRig();
		}
	}

	// Token: 0x060005D9 RID: 1497 RVA: 0x00029F88 File Offset: 0x00028188
	public void ModifyRig()
	{
		if (this.targets == null)
		{
			for (int i = 0; i < 4; i++)
			{
				IKController.Constraint constraint = this.rigConstraints[i];
				if (constraint.originalTargetT)
				{
					TwoBoneIKConstraint tbConstraint = constraint.tbConstraint;
					tbConstraint.weight = constraint.originalWeight;
					tbConstraint.data.target = constraint.originalTargetT;
					Transform transform = tbConstraint.transform;
					transform.position = Vector3.zero;
					transform.rotation = Quaternion.identity;
				}
			}
		}
		else
		{
			Transform transform2 = base.transform;
			for (int j = 0; j < this.targets.Count; j++)
			{
				IKController.Target target = this.targets[j];
				int avatarGoal = (int)target.avatarGoal;
				TwoBoneIKConstraint tbConstraint2 = this.rigConstraints[avatarGoal].tbConstraint;
				if (tbConstraint2)
				{
					Transform transform3 = target.transform;
					if (!transform3)
					{
						transform3 = tbConstraint2.transform;
						Matrix4x4 localToWorldMatrix = transform2.localToWorldMatrix;
						Vector3 vector = localToWorldMatrix.MultiplyPoint(target.position);
						transform3.position = vector;
						Quaternion quaternion = localToWorldMatrix.rotation * Quaternion.Euler(target.rotation);
						transform3.rotation = quaternion;
					}
					tbConstraint2.weight = 1f;
					tbConstraint2.data.target = transform3;
				}
			}
		}
		base.GetComponent<RigBuilder>().Build();
	}

	// Token: 0x060005DA RID: 1498 RVA: 0x0002A0E4 File Offset: 0x000282E4
	public void OnAnimatorIK()
	{
		if (!this.animator)
		{
			return;
		}
		if (this.targets == null)
		{
			for (int i = 0; i < 4; i++)
			{
				this.animator.SetIKPositionWeight((AvatarIKGoal)i, 0f);
				this.animator.SetIKRotationWeight((AvatarIKGoal)i, 0f);
			}
			return;
		}
		Transform transform = base.transform;
		for (int j = 0; j < this.targets.Count; j++)
		{
			IKController.Target target = this.targets[j];
			this.animator.SetIKPositionWeight(target.avatarGoal, 1f);
			this.animator.SetIKRotationWeight(target.avatarGoal, 1f);
			Transform transform2 = target.transform;
			if (!transform2)
			{
				Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
				Vector3 vector = localToWorldMatrix.MultiplyPoint(target.position);
				this.animator.SetIKPosition(target.avatarGoal, vector);
				Quaternion quaternion = localToWorldMatrix.rotation * Quaternion.Euler(target.rotation);
				this.animator.SetIKRotation(target.avatarGoal, quaternion);
			}
			else
			{
				this.animator.SetIKPosition(target.avatarGoal, transform2.position);
				this.animator.SetIKRotation(target.avatarGoal, transform2.rotation);
			}
		}
	}

	// Token: 0x04000686 RID: 1670
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const int cTargetTypeCount = 4;

	// Token: 0x04000687 RID: 1671
	public static string[] IKNames = new string[] { "IKFootL", "IKFootR", "IKHandL", "IKHandR" };

	// Token: 0x04000688 RID: 1672
	public List<IKController.Target> targets;

	// Token: 0x04000689 RID: 1673
	public IKController.Constraint[] rigConstraints = new IKController.Constraint[4];

	// Token: 0x0400068A RID: 1674
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Animator animator;

	// Token: 0x0400068B RID: 1675
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Rig rig;

	// Token: 0x020000E9 RID: 233
	[Serializable]
	public struct Target
	{
		// Token: 0x0400068C RID: 1676
		public AvatarIKGoal avatarGoal;

		// Token: 0x0400068D RID: 1677
		public Transform transform;

		// Token: 0x0400068E RID: 1678
		public Vector3 position;

		// Token: 0x0400068F RID: 1679
		public Vector3 rotation;
	}

	// Token: 0x020000EA RID: 234
	[Serializable]
	public struct Constraint
	{
		// Token: 0x04000690 RID: 1680
		public TwoBoneIKConstraint tbConstraint;

		// Token: 0x04000691 RID: 1681
		public float originalWeight;

		// Token: 0x04000692 RID: 1682
		public Transform originalTargetT;
	}
}
