using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

// Token: 0x0200157A RID: 5498
[Preserve]
public class vp_Attempt : vp_Event
{
	// Token: 0x0600AC3B RID: 44091 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool AlwaysOK()
	{
		return true;
	}

	// Token: 0x0600AC3C RID: 44092 RVA: 0x004061F1 File Offset: 0x004043F1
	public vp_Attempt(string name)
		: base(name)
	{
		this.InitFields();
	}

	// Token: 0x0600AC3D RID: 44093 RVA: 0x00406200 File Offset: 0x00404400
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[] { base.GetType().GetField("Try") };
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[] { base.GetType().GetMethod("AlwaysOK") };
		this.m_DelegateTypes = new Type[] { typeof(vp_Attempt.Tryer) };
		this.Prefixes = new Dictionary<string, int> { { "OnAttempt_", 0 } };
		this.Try = new vp_Attempt.Tryer(vp_Attempt.AlwaysOK);
	}

	// Token: 0x0600AC3E RID: 44094 RVA: 0x00406293 File Offset: 0x00404493
	public override void Register(object t, string m, int v)
	{
		this.Try = (vp_Attempt.Tryer)Delegate.CreateDelegate(this.m_DelegateTypes[v], t, m);
		base.Refresh();
	}

	// Token: 0x0600AC3F RID: 44095 RVA: 0x004062B5 File Offset: 0x004044B5
	public override void Unregister(object t)
	{
		this.Try = new vp_Attempt.Tryer(vp_Attempt.AlwaysOK);
		base.Refresh();
	}

	// Token: 0x04007FE4 RID: 32740
	public vp_Attempt.Tryer Try;

	// Token: 0x0200157B RID: 5499
	// (Invoke) Token: 0x0600AC41 RID: 44097
	public delegate bool Tryer();
}
