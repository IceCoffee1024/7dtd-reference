using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GamePath;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000433 RID: 1075
[Preserve]
public abstract class EAIBase
{
	// Token: 0x060020EF RID: 8431 RVA: 0x000C7533 File Offset: 0x000C5733
	public virtual void Init(EntityAlive _theEntity)
	{
		this.executeDelay = 0.5f;
		this.manager = _theEntity.aiManager;
		this.theEntity = _theEntity;
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void SetData(Dictionary<string, string> data)
	{
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x000C7554 File Offset: 0x000C5754
	[PublicizedFrom(EAccessModifier.Protected)]
	public void GetData(Dictionary<string, string> data, string name, ref float value)
	{
		string text;
		float num;
		if (data.TryGetValue(name, out text) && StringParsers.TryParseFloat(text, out num))
		{
			value = num;
		}
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x000C757C File Offset: 0x000C577C
	[PublicizedFrom(EAccessModifier.Protected)]
	public void GetData(Dictionary<string, string> data, string name, ref int value)
	{
		string text;
		int num;
		if (data.TryGetValue(name, out text) && StringParsers.TryParseSInt32(text, out num))
		{
			value = num;
		}
	}

	// Token: 0x060020F3 RID: 8435
	public abstract bool CanExecute();

	// Token: 0x060020F4 RID: 8436 RVA: 0x000C75A1 File Offset: 0x000C57A1
	public virtual bool Continue()
	{
		return this.CanExecute();
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool IsContinuous()
	{
		return true;
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Start()
	{
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Reset()
	{
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Update()
	{
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x00010C96 File Offset: 0x0000EE96
	public virtual bool IsPathUsageBlocked(PathEntity _path)
	{
		return false;
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x000C75A9 File Offset: 0x000C57A9
	[PublicizedFrom(EAccessModifier.Protected)]
	public static Vector3 GetTargetPos(EntityAlive theEntity)
	{
		if (theEntity.GetAttackTarget() != null)
		{
			return theEntity.GetAttackTarget().position;
		}
		return theEntity.InvestigatePosition;
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x000C75CB File Offset: 0x000C57CB
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool EntityHasTarget(EntityAlive theEntity)
	{
		return theEntity.GetAttackTarget() != null || theEntity.HasInvestigatePosition;
	}

	// Token: 0x170003D9 RID: 985
	// (get) Token: 0x060020FC RID: 8444 RVA: 0x000C75E3 File Offset: 0x000C57E3
	public GameRandom Random
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.manager.random;
		}
	}

	// Token: 0x170003DA RID: 986
	// (get) Token: 0x060020FD RID: 8445 RVA: 0x000C75F0 File Offset: 0x000C57F0
	public float RandomFloat
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.manager.random.RandomFloat;
		}
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x000C7602 File Offset: 0x000C5802
	[PublicizedFrom(EAccessModifier.Protected)]
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public int GetRandom(int maxExclusive)
	{
		return this.manager.random.RandomRange(maxExclusive);
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x000C7615 File Offset: 0x000C5815
	public override string ToString()
	{
		if (this.shortedTypeName == null)
		{
			this.shortedTypeName = this.GetTypeName().Substring(3);
		}
		return this.shortedTypeName;
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x000C7637 File Offset: 0x000C5837
	public string GetTypeName()
	{
		if (this.cachedTypeName == null)
		{
			this.cachedTypeName = base.GetType().Name;
		}
		return this.cachedTypeName;
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x0000640C File Offset: 0x0000460C
	[PublicizedFrom(EAccessModifier.Protected)]
	public EAIBase()
	{
	}

	// Token: 0x040016A4 RID: 5796
	public EAIManager manager;

	// Token: 0x040016A5 RID: 5797
	public EntityAlive theEntity;

	// Token: 0x040016A6 RID: 5798
	public float executeWaitTime;

	// Token: 0x040016A7 RID: 5799
	public float executeDelay;

	// Token: 0x040016A8 RID: 5800
	public int MutexBits;

	// Token: 0x040016A9 RID: 5801
	[PublicizedFrom(EAccessModifier.Private)]
	public string cachedTypeName;

	// Token: 0x040016AA RID: 5802
	[PublicizedFrom(EAccessModifier.Private)]
	public string shortedTypeName;
}
