using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001511 RID: 5393
public class TrajectorySimulation
{
	// Token: 0x0600A8EE RID: 43246 RVA: 0x003EF14C File Offset: 0x003ED34C
	public bool TryGetSolution(out Trajectory.AimTrajectory trajectory)
	{
		if (this.TrajectoryState == TrajectorySimulation.State.DoneWithSolution)
		{
			trajectory = this.SimTrajectories[this.SimTrajectoryIndex];
			return true;
		}
		trajectory = default(Trajectory.AimTrajectory);
		return false;
	}

	// Token: 0x0600A8EF RID: 43247 RVA: 0x003EF178 File Offset: 0x003ED378
	public TrajectorySimulation(EntityAlive owner, EntityAlive target, float maxSimTime, TrajectorySimulation.ProjectileInfo projectile, float renderDuration, Action<TrajectorySimulation> onSimulationComplete)
	{
		this.TrajectoryState = TrajectorySimulation.State.ReadyToSimulate;
		this.Owner = owner;
		this.Target = target;
		this.MaxSimTime = maxSimTime;
		this.Projectile = projectile;
		this.RenderDuration = renderDuration;
		this.LaunchPosition = this.Owner.position;
		this.TargetPosition = this.Target.position;
		this.OnSimulationComplete = onSimulationComplete;
		this.CullPlane = new Plane(Vector3.up, this.TargetPosition - Vector3.up * this.Projectile.ProjectileTargetRadius);
	}

	// Token: 0x0600A8F0 RID: 43248 RVA: 0x003EF220 File Offset: 0x003ED420
	public bool IsValid()
	{
		if (this.TrajectoryState == TrajectorySimulation.State.Invalid)
		{
			return false;
		}
		if (!(this.Owner != null) || !(this.Target != null))
		{
			return false;
		}
		Vector3 position = this.Owner.transform.position;
		Vector3 position2 = this.Target.transform.position;
		float sqrMagnitude = (position - this.LaunchPosition).sqrMagnitude;
		float sqrMagnitude2 = (position2 - this.TargetPosition).sqrMagnitude;
		if (sqrMagnitude > 16f)
		{
			this.TrajectoryState = TrajectorySimulation.State.Invalid;
			return false;
		}
		if (sqrMagnitude2 > 16f)
		{
			this.TrajectoryState = TrajectorySimulation.State.Invalid;
			return false;
		}
		return true;
	}

	// Token: 0x0600A8F1 RID: 43249 RVA: 0x003EF2C4 File Offset: 0x003ED4C4
	[PublicizedFrom(EAccessModifier.Private)]
	public void TickSimulation(int maxIterations = 20)
	{
		if (this.Owner == null || this.Target == null)
		{
			this.TrajectoryState = TrajectorySimulation.State.Invalid;
			this.OnSimulationComplete(this);
			return;
		}
		if (this.TrajectoryState == TrajectorySimulation.State.ReadyToSimulate)
		{
			this.LaunchPosition = this.Owner.getHeadPosition();
			this.TargetPosition = this.Target.position;
			this.SimTrajectoryIndex = 0;
			this.SimTrajectoryCount = Trajectory.Calculate(this.LaunchPosition, this.TargetPosition, this.Projectile.ProjectileSpeed, this.Projectile.ProjectileGravity, this.SimTrajectories);
			if (this.SimTrajectoryCount == 0)
			{
				this.TrajectoryState = TrajectorySimulation.State.DoneWithoutSolution;
				this.OnSimulationComplete(this);
				return;
			}
			this.SimTime = 0f;
			this.SimVelocity = this.SimTrajectories[this.SimTrajectoryIndex].LaunchVelocity;
			this.SimCurrentPos = (this.SimLastPos = this.Owner.getHeadPosition());
			this.TrajectoryState = TrajectorySimulation.State.Simulating;
		}
		if (this.SimTrajectoryIndex >= this.SimTrajectoryCount)
		{
			this.TrajectoryState = TrajectorySimulation.State.DoneWithoutSolution;
			this.OnSimulationComplete(this);
			return;
		}
		if (this.TrajectoryState != TrajectorySimulation.State.Simulating)
		{
			return;
		}
		World world = GameManager.Instance.World;
		while (this.SimTime < this.MaxSimTime)
		{
			if (maxIterations <= 0)
			{
				return;
			}
			if (this.CullPlane.GetDistanceToPoint(this.SimCurrentPos) < 0f)
			{
				break;
			}
			if (this.SimVelocity.magnitude < 1f)
			{
				if (this.RenderDuration > 0f)
				{
					Utils.DrawBounds(new Bounds(this.SimCurrentPos, Vector3.one * this.Projectile.ProjectileRadius), Color.magenta, this.RenderDuration);
					break;
				}
				break;
			}
			else
			{
				Vector3 vector = this.SimVelocity * 0.05f;
				this.SimCurrentPos += vector;
				this.SimVelocity.y = this.SimVelocity.y + this.Projectile.ProjectileGravity * 0.05f;
				if (this.RenderDuration > 0f)
				{
					Debug.DrawLine(this.SimLastPos, this.SimCurrentPos, Color.green, this.RenderDuration);
				}
				float num;
				Vector3 vector2 = vector.NormalizeReturnMagnitude(out num);
				Ray ray = new Ray(this.SimCurrentPos, vector2);
				if (Voxel.Raycast(world, ray, num, 1082195968, 8191, this.Projectile.ProjectileRadius))
				{
					if (Voxel.phyxRaycastHit.distance == 0f)
					{
						if (this.RenderDuration > 0f)
						{
							Utils.DrawBounds(new Bounds(Voxel.phyxRaycastHit.point, Vector3.one * this.Projectile.ProjectileRadius), Color.red, this.RenderDuration);
							break;
						}
						break;
					}
					else
					{
						this.SimCurrentPos += ray.GetPoint(Voxel.phyxRaycastHit.distance);
						this.SimVelocity = Vector3.Reflect(this.SimVelocity, Voxel.phyxRaycastHit.normal);
						this.SimVelocity *= 0.25f;
						float num2 = num - Voxel.phyxRaycastHit.distance;
						if (num2 > 0f)
						{
							this.SimCurrentPos = Voxel.phyxRaycastHit.point + Vector3.Reflect(vector2, Voxel.phyxRaycastHit.normal) * num2;
						}
						if (this.RenderDuration > 0f)
						{
							Debug.DrawRay(Voxel.phyxRaycastHit.point, Voxel.phyxRaycastHit.normal * 0.2f, Color.yellow, this.RenderDuration);
						}
						if (Vector3.Dot(Voxel.phyxRaycastHit.normal, Vector3.up) > 0.707f)
						{
							break;
						}
					}
				}
				this.SimLastPos = this.SimCurrentPos;
				this.SimTime += 0.05f;
				maxIterations--;
			}
		}
		if (MathUtils.DistanceToSegment(this.SimCurrentPos, this.TargetPosition, this.Target.getChestPosition()) < this.Projectile.ProjectileTargetRadius)
		{
			this.TrajectoryState = TrajectorySimulation.State.DoneWithSolution;
			if (this.RenderDuration > 0f)
			{
				Utils.DrawBounds(new Bounds(this.SimCurrentPos, new Vector3(1f, 0f, 1f) * this.Projectile.ProjectileRadius), Color.blue, this.RenderDuration);
			}
			this.OnSimulationComplete(this);
			return;
		}
		this.SimTrajectoryIndex++;
		if (this.SimTrajectoryIndex < this.SimTrajectoryCount)
		{
			this.SimTime = 0f;
			this.SimVelocity = this.SimTrajectories[this.SimTrajectoryIndex].LaunchVelocity;
			this.SimCurrentPos = (this.SimLastPos = this.Owner.getHeadPosition());
			this.TrajectoryState = TrajectorySimulation.State.Simulating;
			return;
		}
		this.TrajectoryState = TrajectorySimulation.State.DoneWithoutSolution;
		this.OnSimulationComplete(this);
	}

	// Token: 0x0600A8F2 RID: 43250 RVA: 0x003EF7AB File Offset: 0x003ED9AB
	public static void Cleanup()
	{
		TrajectorySimulation.Trajectories.Clear();
	}

	// Token: 0x0600A8F3 RID: 43251 RVA: 0x003EF7B7 File Offset: 0x003ED9B7
	public static void Queue(TrajectorySimulation trajectory)
	{
		if (!TrajectorySimulation.Trajectories.Contains(trajectory))
		{
			TrajectorySimulation.Trajectories.Enqueue(trajectory);
		}
		trajectory.TrajectoryState = TrajectorySimulation.State.ReadyToSimulate;
	}

	// Token: 0x0600A8F4 RID: 43252 RVA: 0x003EF7D8 File Offset: 0x003ED9D8
	public static void UpdateSimulationQueue()
	{
		TrajectorySimulation trajectorySimulation;
		if (TrajectorySimulation.Trajectories.TryPeek(out trajectorySimulation))
		{
			trajectorySimulation.TickSimulation(20);
			if (trajectorySimulation.TrajectoryState != TrajectorySimulation.State.Simulating)
			{
				TrajectorySimulation.Trajectories.Dequeue();
			}
		}
	}

	// Token: 0x04007D29 RID: 32041
	public TrajectorySimulation.State TrajectoryState;

	// Token: 0x04007D2A RID: 32042
	public readonly EntityAlive Owner;

	// Token: 0x04007D2B RID: 32043
	public readonly EntityAlive Target;

	// Token: 0x04007D2C RID: 32044
	public readonly float MaxSimTime;

	// Token: 0x04007D2D RID: 32045
	public readonly TrajectorySimulation.ProjectileInfo Projectile;

	// Token: 0x04007D2E RID: 32046
	public readonly float RenderDuration;

	// Token: 0x04007D2F RID: 32047
	[PublicizedFrom(EAccessModifier.Private)]
	public Action<TrajectorySimulation> OnSimulationComplete;

	// Token: 0x04007D30 RID: 32048
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 LaunchPosition;

	// Token: 0x04007D31 RID: 32049
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 TargetPosition;

	// Token: 0x04007D32 RID: 32050
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Trajectory.AimTrajectory[] SimTrajectories = new Trajectory.AimTrajectory[2];

	// Token: 0x04007D33 RID: 32051
	[PublicizedFrom(EAccessModifier.Private)]
	public int SimTrajectoryIndex;

	// Token: 0x04007D34 RID: 32052
	[PublicizedFrom(EAccessModifier.Private)]
	public int SimTrajectoryCount;

	// Token: 0x04007D35 RID: 32053
	[PublicizedFrom(EAccessModifier.Private)]
	public float SimTime;

	// Token: 0x04007D36 RID: 32054
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 SimVelocity;

	// Token: 0x04007D37 RID: 32055
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 SimLastPos;

	// Token: 0x04007D38 RID: 32056
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3 SimCurrentPos;

	// Token: 0x04007D39 RID: 32057
	[PublicizedFrom(EAccessModifier.Private)]
	public Plane CullPlane;

	// Token: 0x04007D3A RID: 32058
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cMaxOwnerDelta = 16f;

	// Token: 0x04007D3B RID: 32059
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cMaxTargetDelta = 16f;

	// Token: 0x04007D3C RID: 32060
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cSimInterval = 0.05f;

	// Token: 0x04007D3D RID: 32061
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Queue<TrajectorySimulation> Trajectories = new Queue<TrajectorySimulation>();

	// Token: 0x02001512 RID: 5394
	public enum State
	{
		// Token: 0x04007D3F RID: 32063
		Init,
		// Token: 0x04007D40 RID: 32064
		Invalid,
		// Token: 0x04007D41 RID: 32065
		ReadyToSimulate,
		// Token: 0x04007D42 RID: 32066
		Simulating,
		// Token: 0x04007D43 RID: 32067
		DoneWithSolution,
		// Token: 0x04007D44 RID: 32068
		DoneWithoutSolution
	}

	// Token: 0x02001513 RID: 5395
	public struct ProjectileInfo
	{
		// Token: 0x04007D45 RID: 32069
		public float ProjectileSpeed;

		// Token: 0x04007D46 RID: 32070
		public float ProjectileGravity;

		// Token: 0x04007D47 RID: 32071
		public float ProjectileRadius;

		// Token: 0x04007D48 RID: 32072
		public float ProjectileTargetRadius;
	}
}
