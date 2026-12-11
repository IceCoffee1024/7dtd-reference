using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001574 RID: 5492
[Preserve]
[Serializable]
public class vp_State
{
	// Token: 0x0600AC0A RID: 44042 RVA: 0x00405603 File Offset: 0x00403803
	public vp_State(string typeName, string name = "Untitled", string path = null, TextAsset asset = null)
	{
		this.TypeName = typeName;
		this.Name = name;
		this.TextAsset = asset;
	}

	// Token: 0x1700142F RID: 5167
	// (get) Token: 0x0600AC0B RID: 44043 RVA: 0x00405621 File Offset: 0x00403821
	// (set) Token: 0x0600AC0C RID: 44044 RVA: 0x00405629 File Offset: 0x00403829
	public bool Enabled
	{
		get
		{
			return this.m_Enabled;
		}
		set
		{
			this.m_Enabled = value;
			if (this.StateManager == null)
			{
				return;
			}
			if (this.m_Enabled)
			{
				this.StateManager.ImposeBlockingList(this);
				return;
			}
			this.StateManager.RelaxBlockingList(this);
		}
	}

	// Token: 0x17001430 RID: 5168
	// (get) Token: 0x0600AC0D RID: 44045 RVA: 0x0040565C File Offset: 0x0040385C
	public bool Blocked
	{
		get
		{
			return this.CurrentlyBlockedBy.Count > 0;
		}
	}

	// Token: 0x17001431 RID: 5169
	// (get) Token: 0x0600AC0E RID: 44046 RVA: 0x0040566C File Offset: 0x0040386C
	public int BlockCount
	{
		get
		{
			return this.CurrentlyBlockedBy.Count;
		}
	}

	// Token: 0x17001432 RID: 5170
	// (get) Token: 0x0600AC0F RID: 44047 RVA: 0x00405679 File Offset: 0x00403879
	public List<vp_State> CurrentlyBlockedBy
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (this.m_CurrentlyBlockedBy == null)
			{
				this.m_CurrentlyBlockedBy = new List<vp_State>();
			}
			return this.m_CurrentlyBlockedBy;
		}
	}

	// Token: 0x0600AC10 RID: 44048 RVA: 0x00405694 File Offset: 0x00403894
	public void AddBlocker(vp_State blocker)
	{
		if (!this.CurrentlyBlockedBy.Contains(blocker))
		{
			this.CurrentlyBlockedBy.Add(blocker);
		}
	}

	// Token: 0x0600AC11 RID: 44049 RVA: 0x004056B0 File Offset: 0x004038B0
	public void RemoveBlocker(vp_State blocker)
	{
		if (this.CurrentlyBlockedBy.Contains(blocker))
		{
			this.CurrentlyBlockedBy.Remove(blocker);
		}
	}

	// Token: 0x04007FC7 RID: 32711
	public vp_StateManager StateManager;

	// Token: 0x04007FC8 RID: 32712
	public string TypeName;

	// Token: 0x04007FC9 RID: 32713
	public string Name;

	// Token: 0x04007FCA RID: 32714
	public TextAsset TextAsset;

	// Token: 0x04007FCB RID: 32715
	public vp_ComponentPreset Preset;

	// Token: 0x04007FCC RID: 32716
	public List<int> StatesToBlock;

	// Token: 0x04007FCD RID: 32717
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public bool m_Enabled;

	// Token: 0x04007FCE RID: 32718
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public List<vp_State> m_CurrentlyBlockedBy;
}
