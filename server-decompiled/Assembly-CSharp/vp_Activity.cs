using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02001576 RID: 5494
[Preserve]
public class vp_Activity : vp_Event
{
	// Token: 0x0600AC1B RID: 44059 RVA: 0x000027FC File Offset: 0x000009FC
	[PublicizedFrom(EAccessModifier.Protected)]
	public static void Empty()
	{
	}

	// Token: 0x0600AC1C RID: 44060 RVA: 0x0001FF61 File Offset: 0x0001E161
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool AlwaysOK()
	{
		return true;
	}

	// Token: 0x0600AC1D RID: 44061 RVA: 0x00405B52 File Offset: 0x00403D52
	public vp_Activity(string name)
		: base(name)
	{
		this.InitFields();
	}

	// Token: 0x17001433 RID: 5171
	// (get) Token: 0x0600AC1E RID: 44062 RVA: 0x00405B77 File Offset: 0x00403D77
	// (set) Token: 0x0600AC1F RID: 44063 RVA: 0x00405B7F File Offset: 0x00403D7F
	public float MinPause
	{
		get
		{
			return this.m_MinPause;
		}
		set
		{
			this.m_MinPause = Mathf.Max(0f, value);
		}
	}

	// Token: 0x17001434 RID: 5172
	// (get) Token: 0x0600AC20 RID: 44064 RVA: 0x00405B92 File Offset: 0x00403D92
	// (set) Token: 0x0600AC21 RID: 44065 RVA: 0x00405B9C File Offset: 0x00403D9C
	public float MinDuration
	{
		get
		{
			return this.m_MinDuration;
		}
		set
		{
			this.m_MinDuration = Mathf.Max(0.001f, value);
			if (this.m_MaxDuration == -1f)
			{
				return;
			}
			if (this.m_MinDuration > this.m_MaxDuration)
			{
				this.m_MinDuration = this.m_MaxDuration;
				Debug.LogWarning("Warning: (vp_Activity) Tried to set MinDuration longer than MaxDuration for '" + base.EventName + "'. Capping at MaxDuration.");
			}
		}
	}

	// Token: 0x17001435 RID: 5173
	// (get) Token: 0x0600AC22 RID: 44066 RVA: 0x00405BFC File Offset: 0x00403DFC
	// (set) Token: 0x0600AC23 RID: 44067 RVA: 0x00405C04 File Offset: 0x00403E04
	public float AutoDuration
	{
		get
		{
			return this.m_MaxDuration;
		}
		set
		{
			if (value == -1f)
			{
				this.m_MaxDuration = value;
				return;
			}
			this.m_MaxDuration = Mathf.Max(0.001f, value);
			if (this.m_MaxDuration < this.m_MinDuration)
			{
				this.m_MaxDuration = this.m_MinDuration;
				Debug.LogWarning("Warning: (vp_Activity) Tried to set MaxDuration shorter than MinDuration for '" + base.EventName + "'. Capping at MinDuration.");
			}
		}
	}

	// Token: 0x17001436 RID: 5174
	// (get) Token: 0x0600AC24 RID: 44068 RVA: 0x00405C68 File Offset: 0x00403E68
	// (set) Token: 0x0600AC25 RID: 44069 RVA: 0x00405CCC File Offset: 0x00403ECC
	public object Argument
	{
		get
		{
			if (this.m_ArgumentType == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Error: (",
					(this != null) ? this.ToString() : null,
					") Tried to fetch argument from '",
					base.EventName,
					"' but this activity takes no parameters."
				}));
				return null;
			}
			return this.m_Argument;
		}
		set
		{
			if (this.m_ArgumentType == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Error: (",
					(this != null) ? this.ToString() : null,
					") Tried to set argument for '",
					base.EventName,
					"' but this activity takes no parameters."
				}));
				return;
			}
			this.m_Argument = value;
		}
	}

	// Token: 0x0600AC26 RID: 44070 RVA: 0x00405D30 File Offset: 0x00403F30
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void InitFields()
	{
		this.m_DelegateTypes = new Type[]
		{
			typeof(vp_Activity.Callback),
			typeof(vp_Activity.Callback),
			typeof(vp_Activity.Condition),
			typeof(vp_Activity.Condition),
			typeof(vp_Activity.Callback),
			typeof(vp_Activity.Callback)
		};
		this.m_Fields = new FieldInfo[]
		{
			base.GetType().GetField("StartCallbacks"),
			base.GetType().GetField("StopCallbacks"),
			base.GetType().GetField("StartConditions"),
			base.GetType().GetField("StopConditions"),
			base.GetType().GetField("FailStartCallbacks"),
			base.GetType().GetField("FailStopCallbacks")
		};
		base.StoreInvokerFieldNames();
		this.m_DefaultMethods = new MethodInfo[]
		{
			base.GetType().GetMethod("Empty"),
			base.GetType().GetMethod("Empty"),
			base.GetType().GetMethod("AlwaysOK"),
			base.GetType().GetMethod("AlwaysOK"),
			base.GetType().GetMethod("Empty"),
			base.GetType().GetMethod("Empty")
		};
		this.Prefixes = new Dictionary<string, int>
		{
			{ "OnStart_", 0 },
			{ "OnStop_", 1 },
			{ "CanStart_", 2 },
			{ "CanStop_", 3 },
			{ "OnFailStart_", 4 },
			{ "OnFailStop_", 5 }
		};
		this.StartCallbacks = new vp_Activity.Callback(vp_Activity.Empty);
		this.StopCallbacks = new vp_Activity.Callback(vp_Activity.Empty);
		this.StartConditions = new vp_Activity.Condition(vp_Activity.AlwaysOK);
		this.StopConditions = new vp_Activity.Condition(vp_Activity.AlwaysOK);
		this.FailStartCallbacks = new vp_Activity.Callback(vp_Activity.Empty);
		this.FailStopCallbacks = new vp_Activity.Callback(vp_Activity.Empty);
	}

	// Token: 0x0600AC27 RID: 44071 RVA: 0x00405F58 File Offset: 0x00404158
	public override void Register(object t, string m, int v)
	{
		base.AddExternalMethodToField(t, this.m_Fields[v], m, this.m_DelegateTypes[v]);
		base.Refresh();
	}

	// Token: 0x0600AC28 RID: 44072 RVA: 0x00405F78 File Offset: 0x00404178
	public override void Unregister(object t)
	{
		base.RemoveExternalMethodFromField(t, this.m_Fields[0]);
		base.RemoveExternalMethodFromField(t, this.m_Fields[1]);
		base.RemoveExternalMethodFromField(t, this.m_Fields[2]);
		base.RemoveExternalMethodFromField(t, this.m_Fields[3]);
		base.RemoveExternalMethodFromField(t, this.m_Fields[4]);
		base.RemoveExternalMethodFromField(t, this.m_Fields[5]);
		base.Refresh();
	}

	// Token: 0x0600AC29 RID: 44073 RVA: 0x00405FE8 File Offset: 0x004041E8
	public bool TryStart(bool startIfAllowed = true)
	{
		if (this.m_Active)
		{
			return false;
		}
		if (Time.time < this.NextAllowedStartTime)
		{
			this.m_Argument = null;
			return false;
		}
		Delegate[] invocationList = this.StartConditions.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (!((vp_Activity.Condition)invocationList[i])())
			{
				this.m_Argument = null;
				if (startIfAllowed)
				{
					this.FailStartCallbacks();
				}
				return false;
			}
		}
		if (startIfAllowed)
		{
			this.Active = true;
		}
		return true;
	}

	// Token: 0x0600AC2A RID: 44074 RVA: 0x00406060 File Offset: 0x00404260
	public bool TryStop(bool stopIfAllowed = true)
	{
		if (!this.m_Active)
		{
			return false;
		}
		if (Time.time < this.NextAllowedStopTime)
		{
			return false;
		}
		Delegate[] invocationList = this.StopConditions.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (!((vp_Activity.Condition)invocationList[i])())
			{
				if (stopIfAllowed)
				{
					this.FailStopCallbacks();
				}
				return false;
			}
		}
		if (stopIfAllowed)
		{
			this.Active = false;
		}
		return true;
	}

	// Token: 0x17001437 RID: 5175
	// (get) Token: 0x0600AC2C RID: 44076 RVA: 0x00406169 File Offset: 0x00404369
	// (set) Token: 0x0600AC2B RID: 44075 RVA: 0x004060CC File Offset: 0x004042CC
	public bool Active
	{
		get
		{
			return this.m_Active;
		}
		set
		{
			if (value && !this.m_Active)
			{
				this.m_Active = true;
				this.StartCallbacks();
				this.NextAllowedStopTime = Time.time + this.m_MinDuration;
				if (this.m_MaxDuration > 0f)
				{
					vp_Timer.In(this.m_MaxDuration, delegate
					{
						this.Stop(0f);
					}, this.m_ForceStopTimer);
					return;
				}
			}
			else if (!value && this.m_Active)
			{
				this.m_Active = false;
				this.StopCallbacks();
				this.NextAllowedStartTime = Time.time + this.m_MinPause;
				this.m_Argument = null;
			}
		}
	}

	// Token: 0x0600AC2D RID: 44077 RVA: 0x00406171 File Offset: 0x00404371
	public void Start(float forcedActiveDuration = 0f)
	{
		this.Active = true;
		if (forcedActiveDuration > 0f)
		{
			this.NextAllowedStopTime = Time.time + forcedActiveDuration;
		}
	}

	// Token: 0x0600AC2E RID: 44078 RVA: 0x0040618F File Offset: 0x0040438F
	public void Stop(float forcedPauseDuration = 0f)
	{
		this.Active = false;
		if (forcedPauseDuration > 0f)
		{
			this.NextAllowedStartTime = Time.time + forcedPauseDuration;
		}
	}

	// Token: 0x0600AC2F RID: 44079 RVA: 0x004061AD File Offset: 0x004043AD
	public void Disallow(float duration)
	{
		this.NextAllowedStartTime = Time.time + duration;
	}

	// Token: 0x04007FD6 RID: 32726
	public vp_Activity.Callback StartCallbacks;

	// Token: 0x04007FD7 RID: 32727
	public vp_Activity.Callback StopCallbacks;

	// Token: 0x04007FD8 RID: 32728
	public vp_Activity.Condition StartConditions;

	// Token: 0x04007FD9 RID: 32729
	public vp_Activity.Condition StopConditions;

	// Token: 0x04007FDA RID: 32730
	public vp_Activity.Callback FailStartCallbacks;

	// Token: 0x04007FDB RID: 32731
	public vp_Activity.Callback FailStopCallbacks;

	// Token: 0x04007FDC RID: 32732
	[PublicizedFrom(EAccessModifier.Protected)]
	public vp_Timer.Handle m_ForceStopTimer = new vp_Timer.Handle();

	// Token: 0x04007FDD RID: 32733
	[PublicizedFrom(EAccessModifier.Protected)]
	public object m_Argument;

	// Token: 0x04007FDE RID: 32734
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool m_Active;

	// Token: 0x04007FDF RID: 32735
	public float NextAllowedStartTime;

	// Token: 0x04007FE0 RID: 32736
	public float NextAllowedStopTime;

	// Token: 0x04007FE1 RID: 32737
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_MinPause;

	// Token: 0x04007FE2 RID: 32738
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_MinDuration;

	// Token: 0x04007FE3 RID: 32739
	[PublicizedFrom(EAccessModifier.Private)]
	public float m_MaxDuration = -1f;

	// Token: 0x02001577 RID: 5495
	// (Invoke) Token: 0x0600AC32 RID: 44082
	public delegate void Callback();

	// Token: 0x02001578 RID: 5496
	// (Invoke) Token: 0x0600AC36 RID: 44086
	public delegate bool Condition();
}
