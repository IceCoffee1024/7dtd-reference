using System;

// Token: 0x0200098C RID: 2444
public abstract class BaseObjectiveModifier
{
	// Token: 0x1700079F RID: 1951
	// (get) Token: 0x060046D9 RID: 18137 RVA: 0x001C1307 File Offset: 0x001BF507
	// (set) Token: 0x060046DA RID: 18138 RVA: 0x001C130F File Offset: 0x001BF50F
	public BaseObjective OwnerObjective { get; set; }

	// Token: 0x060046DB RID: 18139 RVA: 0x0000640C File Offset: 0x0000460C
	public BaseObjectiveModifier()
	{
	}

	// Token: 0x060046DC RID: 18140 RVA: 0x001C1318 File Offset: 0x001BF518
	public void HandleAddHooks()
	{
		this.AddHooks();
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x001C1320 File Offset: 0x001BF520
	public void HandleRemoveHooks()
	{
		this.RemoveHooks();
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void AddHooks()
	{
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void RemoveHooks()
	{
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x0001FF22 File Offset: 0x0001E122
	public virtual BaseObjectiveModifier Clone()
	{
		return null;
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x001C1328 File Offset: 0x001BF528
	public virtual void ParseProperties(DynamicProperties properties)
	{
		this.Properties = properties;
		this.OwnerObjective.OwnerQuestClass.HandleVariablesForProperties(properties);
	}

	// Token: 0x0400392D RID: 14637
	public DynamicProperties Properties;
}
