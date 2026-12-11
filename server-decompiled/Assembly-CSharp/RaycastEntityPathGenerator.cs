using System;
using System.Collections;
using System.Collections.Generic;
using RaycastPathing;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020008F3 RID: 2291
[Preserve]
public class RaycastEntityPathGenerator
{
	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x060041C5 RID: 16837 RVA: 0x0019E1A1 File Offset: 0x0019C3A1
	// (set) Token: 0x060041C6 RID: 16838 RVA: 0x0019E1A9 File Offset: 0x0019C3A9
	public World GameWorld
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x17000709 RID: 1801
	// (get) Token: 0x060041C7 RID: 16839 RVA: 0x0019E1B2 File Offset: 0x0019C3B2
	// (set) Token: 0x060041C8 RID: 16840 RVA: 0x0019E1BA File Offset: 0x0019C3BA
	public EntityAlive Entity
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700070A RID: 1802
	// (get) Token: 0x060041C9 RID: 16841 RVA: 0x0019E1C3 File Offset: 0x0019C3C3
	// (set) Token: 0x060041CA RID: 16842 RVA: 0x0019E1CB File Offset: 0x0019C3CB
	public virtual RaycastPath Path
	{
		get; [PublicizedFrom(EAccessModifier.Protected)]
		set;
	}

	// Token: 0x1700070B RID: 1803
	// (get) Token: 0x060041CB RID: 16843 RVA: 0x0019E1D4 File Offset: 0x0019C3D4
	// (set) Token: 0x060041CC RID: 16844 RVA: 0x0019E1DC File Offset: 0x0019C3DC
	public bool isBuildingPath
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x1700070C RID: 1804
	// (get) Token: 0x060041CD RID: 16845 RVA: 0x0019E1E5 File Offset: 0x0019C3E5
	// (set) Token: 0x060041CE RID: 16846 RVA: 0x0019E1ED File Offset: 0x0019C3ED
	public bool isPathReady
	{
		get; [PublicizedFrom(EAccessModifier.Private)]
		set;
	}

	// Token: 0x060041CF RID: 16847 RVA: 0x0019E1F6 File Offset: 0x0019C3F6
	public RaycastEntityPathGenerator(World _world, EntityAlive _entity)
	{
		this.GameWorld = _world;
		this.Entity = _entity;
	}

	// Token: 0x060041D0 RID: 16848 RVA: 0x0019E20C File Offset: 0x0019C40C
	public Vector3[] pathToArray()
	{
		Vector3[] array = new Vector3[this.Path.Nodes.Count - 1];
		for (int i = 0; i < this.Path.Nodes.Count; i++)
		{
			array[i] = this.Path.Nodes[i].Position;
		}
		return array;
	}

	// Token: 0x060041D1 RID: 16849 RVA: 0x0019E26C File Offset: 0x0019C46C
	public List<Vector3> pathToList()
	{
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < this.Path.Nodes.Count; i++)
		{
			list.Add(this.Path.Nodes[i].Position);
		}
		list.Reverse();
		return list;
	}

	// Token: 0x060041D2 RID: 16850 RVA: 0x0019E2BD File Offset: 0x0019C4BD
	public void CreatePath(Vector3 start, Vector3 end, float speed, bool canBreakBlocks, float yHeightOffset = 0f)
	{
		this.cleanupPath();
		this.InitPath(start, end);
		this.beginPathProc();
	}

	// Token: 0x060041D3 RID: 16851 RVA: 0x0019E2D3 File Offset: 0x0019C4D3
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void InitPath(Vector3 start, Vector3 end)
	{
		this.Path = new RaycastPath(start, end);
	}

	// Token: 0x060041D4 RID: 16852 RVA: 0x0019E2E2 File Offset: 0x0019C4E2
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual IEnumerator BuildPathProc()
	{
		this.finalizePathProc();
		yield break;
	}

	// Token: 0x060041D5 RID: 16853 RVA: 0x0019E2F1 File Offset: 0x0019C4F1
	[PublicizedFrom(EAccessModifier.Private)]
	public void beginPathProc()
	{
		this.isBuildingPath = true;
		this.StartCoroutine(this.BuildPathProc());
	}

	// Token: 0x060041D6 RID: 16854 RVA: 0x0019E306 File Offset: 0x0019C506
	[PublicizedFrom(EAccessModifier.Private)]
	public void abortPathProc()
	{
		this.StopCoroutine(this.BuildPathProc());
		this.isBuildingPath = false;
	}

	// Token: 0x060041D7 RID: 16855 RVA: 0x0019E31B File Offset: 0x0019C51B
	[PublicizedFrom(EAccessModifier.Protected)]
	public void finalizePathProc()
	{
		this.isBuildingPath = false;
		this.isPathReady = true;
	}

	// Token: 0x060041D8 RID: 16856 RVA: 0x0019E32B File Offset: 0x0019C52B
	public void Clear()
	{
		this.cleanupPath();
	}

	// Token: 0x060041D9 RID: 16857 RVA: 0x0019E333 File Offset: 0x0019C533
	[PublicizedFrom(EAccessModifier.Private)]
	public void cleanupPath()
	{
		this.isPathReady = false;
		if (this.Path != null)
		{
			this.abortPathProc();
			this.Path.Destruct();
			this.Path = null;
		}
	}

	// Token: 0x060041DA RID: 16858 RVA: 0x0019E35C File Offset: 0x0019C55C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void StartCoroutine(IEnumerator task)
	{
		GameManager.Instance.StartCoroutine(task);
	}

	// Token: 0x060041DB RID: 16859 RVA: 0x0019E36A File Offset: 0x0019C56A
	[PublicizedFrom(EAccessModifier.Protected)]
	public void StopCoroutine(IEnumerator task)
	{
		GameManager.Instance.StopCoroutine(task);
	}

	// Token: 0x060041DC RID: 16860 RVA: 0x0019E377 File Offset: 0x0019C577
	public bool IsConfinedSpace(Vector3 pos, float size, bool debugDraw = false)
	{
		return RaycastPathWorldUtils.IsConfinedSpace(this.GameWorld, pos, size, debugDraw);
	}
}
