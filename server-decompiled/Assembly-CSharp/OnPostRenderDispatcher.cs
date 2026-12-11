using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020014A0 RID: 5280
public class OnPostRenderDispatcher : MonoBehaviour
{
	// Token: 0x0600A528 RID: 42280 RVA: 0x003DB9E3 File Offset: 0x003D9BE3
	[PublicizedFrom(EAccessModifier.Protected)]
	public void Awake()
	{
		OnPostRenderDispatcher.Instance = this;
	}

	// Token: 0x0600A529 RID: 42281 RVA: 0x003DB9EC File Offset: 0x003D9BEC
	[PublicizedFrom(EAccessModifier.Protected)]
	public void OnPostRender()
	{
		for (int i = 0; i < this.listeners.Count; i++)
		{
			this.listeners[i].OnPostRender();
		}
	}

	// Token: 0x0600A52A RID: 42282 RVA: 0x003DBA20 File Offset: 0x003D9C20
	public void Add(IOnPostRender _p)
	{
		this.listeners.Add(_p);
	}

	// Token: 0x0600A52B RID: 42283 RVA: 0x003DBA2E File Offset: 0x003D9C2E
	public void Remove(IOnPostRender _p)
	{
		this.listeners.Remove(_p);
	}

	// Token: 0x04007B8B RID: 31627
	public static OnPostRenderDispatcher Instance;

	// Token: 0x04007B8C RID: 31628
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<IOnPostRender> listeners = new List<IOnPostRender>();
}
