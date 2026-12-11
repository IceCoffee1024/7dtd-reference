using System;
using System.Collections.Generic;
using RaycastPathing;
using UnityEngine.Scripting;

// Token: 0x020008F2 RID: 2290
[Preserve]
public class RaycastPathManager
{
	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x060041BC RID: 16828 RVA: 0x0019E0EF File Offset: 0x0019C2EF
	public static RaycastPathManager Instance
	{
		get
		{
			return RaycastPathManager.instance;
		}
	}

	// Token: 0x060041BD RID: 16829 RVA: 0x0019E0F6 File Offset: 0x0019C2F6
	public static void Init()
	{
		RaycastPathManager.instance = new RaycastPathManager();
		RaycastPathManager.instance._Init();
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Private)]
	public void _Init()
	{
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x0019E10C File Offset: 0x0019C30C
	public void Add(RaycastPath path)
	{
		if (!this.paths.Contains(path))
		{
			this.paths.Add(path);
		}
	}

	// Token: 0x060041C0 RID: 16832 RVA: 0x0019E128 File Offset: 0x0019C328
	public void Remove(RaycastPath path)
	{
		if (this.paths.Contains(path))
		{
			this.paths.Remove(path);
		}
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0019E145 File Offset: 0x0019C345
	public void Update()
	{
		if (RaycastPathManager.DebugModeEnabled)
		{
			this._DebugDraw();
		}
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x0019E154 File Offset: 0x0019C354
	[PublicizedFrom(EAccessModifier.Private)]
	public void _DebugDraw()
	{
		for (int i = 0; i < this.paths.Count; i++)
		{
			this.paths[i].DebugDraw();
		}
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x0019E188 File Offset: 0x0019C388
	public static implicit operator bool(RaycastPathManager exists)
	{
		return exists != null;
	}

	// Token: 0x040035A9 RID: 13737
	public static bool DebugModeEnabled;

	// Token: 0x040035AA RID: 13738
	[PublicizedFrom(EAccessModifier.Protected)]
	public List<RaycastPath> paths = new List<RaycastPath>();

	// Token: 0x040035AB RID: 13739
	[PublicizedFrom(EAccessModifier.Private)]
	public static RaycastPathManager instance;
}
