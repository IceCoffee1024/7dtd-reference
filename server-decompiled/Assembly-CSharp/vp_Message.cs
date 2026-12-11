using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine.Scripting;

// Token: 0x02001596 RID: 5526
[Preserve]
public class vp_Message : vp_Event
{
	// Token: 0x0600ACBF RID: 44223 RVA: 0x000027FC File Offset: 0x000009FC
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public static void Empty()
	{
	}

	// Token: 0x0600ACC0 RID: 44224 RVA: 0x004061F1 File Offset: 0x004043F1
	[Preserve]
	public vp_Message(string name)
		: base(name)
	{
		this.InitFields();
	}

	// Token: 0x0600ACC1 RID: 44225 RVA: 0x004085E0 File Offset: 0x004067E0
	[Preserve]
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_Fields = new FieldInfo[] { base.GetType().GetField("Send") };
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[] { base.GetType().GetMethod("Empty") };
		this.m_DelegateTypes = new Type[] { typeof(vp_Message.Sender) };
		this.Prefixes = new Dictionary<string, int> { { "OnMessage_", 0 } };
		this.Send = new vp_Message.Sender(vp_Message.Empty);
	}

	// Token: 0x0600ACC2 RID: 44226 RVA: 0x00408673 File Offset: 0x00406873
	[Preserve]
	public override void Register(object t, string m, int v)
	{
		this.Send = (vp_Message.Sender)Delegate.Combine(this.Send, (vp_Message.Sender)Delegate.CreateDelegate(this.m_DelegateTypes[v], t, m));
		base.Refresh();
	}

	// Token: 0x0600ACC3 RID: 44227 RVA: 0x004086A5 File Offset: 0x004068A5
	[Preserve]
	public override void Unregister(object t)
	{
		base.RemoveExternalMethodFromField(t, this.m_Fields[0]);
		base.Refresh();
	}

	// Token: 0x04008000 RID: 32768
	[Preserve]
	public vp_Message.Sender Send;

	// Token: 0x02001597 RID: 5527
	// (Invoke) Token: 0x0600ACC5 RID: 44229
	[Preserve]
	public delegate void Sender();
}
