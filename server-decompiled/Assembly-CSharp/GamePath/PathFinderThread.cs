using System;
using UnityEngine;

namespace GamePath
{
	// Token: 0x0200194D RID: 6477
	public class PathFinderThread
	{
		// Token: 0x0600C74E RID: 51022 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetFinishedCount()
		{
			return 0;
		}

		// Token: 0x0600C74F RID: 51023 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual int GetQueueCount()
		{
			return 0;
		}

		// Token: 0x0600C750 RID: 51024 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void StartWorkerThreads()
		{
		}

		// Token: 0x0600C751 RID: 51025 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Cleanup()
		{
		}

		// Token: 0x0600C752 RID: 51026 RVA: 0x00010C96 File Offset: 0x0000EE96
		public virtual bool IsCalculatingPath(int _entityId)
		{
			return false;
		}

		// Token: 0x0600C753 RID: 51027 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void FindPath(EntityAlive _entity, Vector3 _targetPos, float _speed, bool _canBreak, EAIBase _aiTask)
		{
		}

		// Token: 0x0600C754 RID: 51028 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void FindPath(EntityAlive _entity, Vector3 _startPos, Vector3 _targetPos, float _speed, bool _canBreak, EAIBase _aiTask)
		{
		}

		// Token: 0x0600C755 RID: 51029 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void FindPath(PathInfo _pathInfo)
		{
		}

		// Token: 0x0600C756 RID: 51030 RVA: 0x0001FF22 File Offset: 0x0001E122
		public virtual PathInfo GetPath(int _entityId)
		{
			return null;
		}

		// Token: 0x0600C757 RID: 51031 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void RemovePathsFor(int _entityId)
		{
		}

		// Token: 0x0400967C RID: 38524
		public static PathFinderThread Instance;
	}
}
