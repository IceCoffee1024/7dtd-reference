using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

// Token: 0x02001598 RID: 5528
[Preserve]
public class vp_Message<V> : vp_Message
{
	// Token: 0x0600ACC8 RID: 44232 RVA: 0x000027FC File Offset: 0x000009FC
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public static void Empty<T>(T value)
	{
	}

	// Token: 0x0600ACC9 RID: 44233 RVA: 0x004086BC File Offset: 0x004068BC
	[Preserve]
	public vp_Message(string name)
		: base(name)
	{
	}

	// Token: 0x0600ACCA RID: 44234 RVA: 0x004086C8 File Offset: 0x004068C8
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[] { base.GetType().GetField("Send") };
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[] { base.GetStaticGenericMethod(base.GetType(), "Empty", this.m_ArgumentType, typeof(void)) };
		this.m_DelegateTypes = new Type[] { typeof(vp_Message<>.Sender<>) };
		this.Prefixes = new Dictionary<string, int> { { "OnMessage_", 0 } };
		this.Send = new vp_Message<V>.Sender<V>(vp_Message<V>.Empty<V>);
		if (this.m_DefaultMethods[0] != null)
		{
			base.SetFieldToLocalMethod(this.m_Fields[0], this.m_DefaultMethods[0], base.MakeGenericType(this.m_DelegateTypes[0]));
		}
	}

	// Token: 0x0600ACCB RID: 44235 RVA: 0x004087A0 File Offset: 0x004069A0
	[Preserve]
	public override void Register(object t, string m, int v)
	{
		if (m == null)
		{
			return;
		}
		base.AddExternalMethodToField(t, this.m_Fields[v], m, base.MakeGenericType(this.m_DelegateTypes[v]));
		base.Refresh();
	}

	// Token: 0x0600ACCC RID: 44236 RVA: 0x004086A5 File Offset: 0x004068A5
	[Preserve]
	public override void Unregister(object t)
	{
		base.RemoveExternalMethodFromField(t, this.m_Fields[0]);
		base.Refresh();
	}

	// Token: 0x04008001 RID: 32769
	[Preserve]
	public new vp_Message<V>.Sender<V> Send;

	// Token: 0x02001599 RID: 5529
	// (Invoke) Token: 0x0600ACCE RID: 44238
	[Preserve]
	public delegate void Sender<T>(T value);
}
