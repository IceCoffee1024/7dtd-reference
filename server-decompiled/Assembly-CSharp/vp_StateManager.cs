using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001575 RID: 5493
[Preserve]
public class vp_StateManager
{
	// Token: 0x0600AC12 RID: 44050 RVA: 0x004056D0 File Offset: 0x004038D0
	public vp_StateManager(vp_Component component, List<vp_State> states)
	{
		this.m_States = states;
		this.m_Component = component;
		this.m_Component.RefreshDefaultState();
		this.m_StateIds = new Dictionary<string, int>(StringComparer.CurrentCulture);
		foreach (vp_State vp_State in this.m_States)
		{
			vp_State.StateManager = this;
			if (!this.m_StateIds.ContainsKey(vp_State.Name))
			{
				this.m_StateIds.Add(vp_State.Name, this.m_States.IndexOf(vp_State));
			}
			else
			{
				string[] array = new string[7];
				array[0] = "Warning: ";
				int num = 1;
				Type type = this.m_Component.GetType();
				array[num] = ((type != null) ? type.ToString() : null);
				array[2] = " on '";
				array[3] = this.m_Component.name;
				array[4] = "' has more than one state named: '";
				array[5] = vp_State.Name;
				array[6] = "'. Only the topmost one will be used.";
				Debug.LogWarning(string.Concat(array));
				this.m_States[this.m_DefaultId].StatesToBlock.Add(this.m_States.IndexOf(vp_State));
			}
			if (vp_State.Preset == null)
			{
				vp_State.Preset = new vp_ComponentPreset();
			}
			if (vp_State.TextAsset != null)
			{
				vp_State.Preset.LoadFromTextAsset(vp_State.TextAsset);
			}
		}
		this.m_DefaultId = this.m_States.Count - 1;
	}

	// Token: 0x0600AC13 RID: 44051 RVA: 0x00405868 File Offset: 0x00403A68
	public void ImposeBlockingList(vp_State blocker)
	{
		if (blocker == null)
		{
			return;
		}
		if (blocker.StatesToBlock == null)
		{
			return;
		}
		if (this.m_States == null)
		{
			return;
		}
		foreach (int num in blocker.StatesToBlock)
		{
			this.m_States[num].AddBlocker(blocker);
		}
	}

	// Token: 0x0600AC14 RID: 44052 RVA: 0x004058DC File Offset: 0x00403ADC
	public void RelaxBlockingList(vp_State blocker)
	{
		if (blocker == null)
		{
			return;
		}
		if (blocker.StatesToBlock == null)
		{
			return;
		}
		if (this.m_States == null)
		{
			return;
		}
		foreach (int num in blocker.StatesToBlock)
		{
			this.m_States[num].RemoveBlocker(blocker);
		}
	}

	// Token: 0x0600AC15 RID: 44053 RVA: 0x00405950 File Offset: 0x00403B50
	public void SetState(string state, bool setEnabled = true)
	{
		if (!vp_StateManager.AppPlaying())
		{
			return;
		}
		if (!this.m_StateIds.TryGetValue(state, out this.m_TargetId))
		{
			return;
		}
		if (this.m_TargetId == this.m_DefaultId && !setEnabled)
		{
			Debug.LogWarning(vp_StateManager.m_DefaultStateNoDisableMessage);
			return;
		}
		this.m_States[this.m_TargetId].Enabled = setEnabled;
		this.CombineStates();
		this.m_Component.Refresh();
	}

	// Token: 0x0600AC16 RID: 44054 RVA: 0x004059C0 File Offset: 0x00403BC0
	public void Reset()
	{
		if (!vp_StateManager.AppPlaying())
		{
			return;
		}
		foreach (vp_State vp_State in this.m_States)
		{
			vp_State.Enabled = false;
		}
		this.m_States[this.m_DefaultId].Enabled = true;
		this.m_TargetId = this.m_DefaultId;
		this.CombineStates();
	}

	// Token: 0x0600AC17 RID: 44055 RVA: 0x00405A44 File Offset: 0x00403C44
	public void CombineStates()
	{
		for (int i = this.m_States.Count - 1; i > -1; i--)
		{
			if ((i == this.m_DefaultId || (this.m_States[i].Enabled && !this.m_States[i].Blocked && !(this.m_States[i].TextAsset == null))) && this.m_States[i].Preset != null && !(this.m_States[i].Preset.ComponentType == null))
			{
				vp_ComponentPreset.Apply(this.m_Component, this.m_States[i].Preset);
			}
		}
	}

	// Token: 0x0600AC18 RID: 44056 RVA: 0x00405B05 File Offset: 0x00403D05
	public bool IsEnabled(string state)
	{
		return vp_StateManager.AppPlaying() && this.m_StateIds.TryGetValue(state, out this.m_TargetId) && this.m_States[this.m_TargetId].Enabled;
	}

	// Token: 0x0600AC19 RID: 44057 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool AppPlaying()
	{
		return true;
	}

	// Token: 0x04007FCF RID: 32719
	[PublicizedFrom(EAccessModifier.Private)]
	public vp_Component m_Component;

	// Token: 0x04007FD0 RID: 32720
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<vp_State> m_States;

	// Token: 0x04007FD1 RID: 32721
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<string, int> m_StateIds;

	// Token: 0x04007FD2 RID: 32722
	[PublicizedFrom(EAccessModifier.Private)]
	public static string m_AppNotPlayingMessage = "Error: StateManager can only be accessed while application is playing.";

	// Token: 0x04007FD3 RID: 32723
	[PublicizedFrom(EAccessModifier.Private)]
	public static string m_DefaultStateNoDisableMessage = "Warning: The 'Default' state cannot be disabled.";

	// Token: 0x04007FD4 RID: 32724
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_DefaultId;

	// Token: 0x04007FD5 RID: 32725
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_TargetId;
}
