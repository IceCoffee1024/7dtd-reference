using System;

namespace GamePath
{
	// Token: 0x02001956 RID: 6486
	public class PathNavigate
	{
		// Token: 0x0600C761 RID: 51041 RVA: 0x00492BEA File Offset: 0x00490DEA
		public PathNavigate(EntityAlive _ea)
		{
			this.theEntity = _ea;
			this.inWater = false;
			this.canDrown = false;
		}

		// Token: 0x0600C762 RID: 51042 RVA: 0x00492C07 File Offset: 0x00490E07
		public void setMoveSpeed(float _b)
		{
			this.speed = _b;
		}

		// Token: 0x0600C763 RID: 51043 RVA: 0x00492C10 File Offset: 0x00490E10
		public void setCanDrown(bool _b)
		{
			this.canDrown = _b;
		}

		// Token: 0x0600C764 RID: 51044 RVA: 0x00492C19 File Offset: 0x00490E19
		public bool getCanDrown()
		{
			return this.canDrown;
		}

		// Token: 0x0600C765 RID: 51045 RVA: 0x00492C21 File Offset: 0x00490E21
		public bool noPath()
		{
			return this.currentPath == null || this.currentPath.isFinished();
		}

		// Token: 0x0600C766 RID: 51046 RVA: 0x00492C38 File Offset: 0x00490E38
		public bool isPlanningPath()
		{
			return PathFinderThread.Instance.IsCalculatingPath(this.theEntity.entityId);
		}

		// Token: 0x0600C767 RID: 51047 RVA: 0x00492C4F File Offset: 0x00490E4F
		public bool noPathAndNotPlanningOne()
		{
			return this.noPath() && !PathFinderThread.Instance.IsCalculatingPath(this.theEntity.entityId);
		}

		// Token: 0x0600C768 RID: 51048 RVA: 0x00492C73 File Offset: 0x00490E73
		public bool HasPath()
		{
			return this.currentPath != null && !this.currentPath.isFinished();
		}

		// Token: 0x0600C769 RID: 51049 RVA: 0x00492C8D File Offset: 0x00490E8D
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool canNavigate()
		{
			return this.theEntity.CanNavigatePath();
		}

		// Token: 0x0600C76A RID: 51050 RVA: 0x00492C9A File Offset: 0x00490E9A
		public void clearPath()
		{
			if (this.currentPath != null)
			{
				this.currentPath.Destruct();
			}
			this.currentPath = null;
		}

		// Token: 0x0600C76B RID: 51051 RVA: 0x00492CB6 File Offset: 0x00490EB6
		public PathEntity getPath()
		{
			return this.currentPath;
		}

		// Token: 0x0600C76C RID: 51052 RVA: 0x00492CBE File Offset: 0x00490EBE
		public void ShortenEnd(float _distance)
		{
			if (this.currentPath != null)
			{
				this.currentPath.ShortenEnd(_distance);
			}
		}

		// Token: 0x0600C76D RID: 51053 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void GetPathTo(PathInfo _pathInfo)
		{
		}

		// Token: 0x0600C76E RID: 51054 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void GetPathToEntity(PathInfo _pathInfo, EntityAlive _entity)
		{
		}

		// Token: 0x0600C76F RID: 51055 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool SetPath(PathInfo _pathInfo, float _speed)
		{
			return false;
		}

		// Token: 0x0600C770 RID: 51056 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void UpdateNavigation()
		{
		}

		// Token: 0x0600C771 RID: 51057 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void CreatePath()
		{
		}

		// Token: 0x0400969E RID: 38558
		public PathInfo pathInfo;

		// Token: 0x0400969F RID: 38559
		[PublicizedFrom(EAccessModifier.Protected)]
		public EntityAlive theEntity;

		// Token: 0x040096A0 RID: 38560
		[PublicizedFrom(EAccessModifier.Protected)]
		public PathEntity currentPath;

		// Token: 0x040096A1 RID: 38561
		[PublicizedFrom(EAccessModifier.Protected)]
		public float speed;

		// Token: 0x040096A2 RID: 38562
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool canBreakBlocks;

		// Token: 0x040096A3 RID: 38563
		[PublicizedFrom(EAccessModifier.Protected)]
		public int curNavTicks;

		// Token: 0x040096A4 RID: 38564
		[PublicizedFrom(EAccessModifier.Protected)]
		public int prevNavTicks;

		// Token: 0x040096A5 RID: 38565
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool inWater;

		// Token: 0x040096A6 RID: 38566
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool canDrown;
	}
}
