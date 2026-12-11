using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020015C4 RID: 5572
public class vp_Timer : MonoBehaviour
{
	// Token: 0x17001443 RID: 5187
	// (get) Token: 0x0600ADBB RID: 44475 RVA: 0x0040CE50 File Offset: 0x0040B050
	public bool WasAddedCorrectly
	{
		get
		{
			return Application.isPlaying && !(base.gameObject != vp_Timer.m_MainObject);
		}
	}

	// Token: 0x0600ADBC RID: 44476 RVA: 0x0040CE70 File Offset: 0x0040B070
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		if (!this.WasAddedCorrectly)
		{
			global::UnityEngine.Object.Destroy(this);
			return;
		}
	}

	// Token: 0x0600ADBD RID: 44477 RVA: 0x0040CE84 File Offset: 0x0040B084
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		vp_Timer.m_EventBatch = 0;
		while (vp_Timer.m_Active.Count > 0 && vp_Timer.m_EventBatch < vp_Timer.MaxEventsPerFrame)
		{
			if (vp_Timer.m_EventIterator < 0)
			{
				vp_Timer.m_EventIterator = vp_Timer.m_Active.Count - 1;
				return;
			}
			if (vp_Timer.m_EventIterator > vp_Timer.m_Active.Count - 1)
			{
				vp_Timer.m_EventIterator = vp_Timer.m_Active.Count - 1;
			}
			if (Time.time >= vp_Timer.m_Active[vp_Timer.m_EventIterator].DueTime || vp_Timer.m_Active[vp_Timer.m_EventIterator].Id == 0)
			{
				vp_Timer.m_Active[vp_Timer.m_EventIterator].Execute();
			}
			else if (vp_Timer.m_Active[vp_Timer.m_EventIterator].Paused)
			{
				vp_Timer.m_Active[vp_Timer.m_EventIterator].DueTime += Time.deltaTime;
			}
			else
			{
				vp_Timer.m_Active[vp_Timer.m_EventIterator].LifeTime += Time.deltaTime;
			}
			vp_Timer.m_EventIterator--;
			vp_Timer.m_EventBatch++;
		}
	}

	// Token: 0x0600ADBE RID: 44478 RVA: 0x0040CFAD File Offset: 0x0040B1AD
	public static void In(float delay, vp_Timer.Callback callback, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, callback, null, null, timerHandle, 1, -1f);
	}

	// Token: 0x0600ADBF RID: 44479 RVA: 0x0040CFBF File Offset: 0x0040B1BF
	public static void In(float delay, vp_Timer.Callback callback, int iterations, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, callback, null, null, timerHandle, iterations, -1f);
	}

	// Token: 0x0600ADC0 RID: 44480 RVA: 0x0040CFD1 File Offset: 0x0040B1D1
	public static void In(float delay, vp_Timer.Callback callback, int iterations, float interval, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, callback, null, null, timerHandle, iterations, interval);
	}

	// Token: 0x0600ADC1 RID: 44481 RVA: 0x0040CFE0 File Offset: 0x0040B1E0
	public static void In(float delay, vp_Timer.ArgCallback callback, object arguments, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, null, callback, arguments, timerHandle, 1, -1f);
	}

	// Token: 0x0600ADC2 RID: 44482 RVA: 0x0040CFF2 File Offset: 0x0040B1F2
	public static void In(float delay, vp_Timer.ArgCallback callback, object arguments, int iterations, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, null, callback, arguments, timerHandle, iterations, -1f);
	}

	// Token: 0x0600ADC3 RID: 44483 RVA: 0x0040D005 File Offset: 0x0040B205
	public static void In(float delay, vp_Timer.ArgCallback callback, object arguments, int iterations, float interval, vp_Timer.Handle timerHandle = null)
	{
		vp_Timer.Schedule(delay, null, callback, arguments, timerHandle, iterations, interval);
	}

	// Token: 0x0600ADC4 RID: 44484 RVA: 0x0040D015 File Offset: 0x0040B215
	public static void Start(vp_Timer.Handle timerHandle)
	{
		vp_Timer.Schedule(315360000f, delegate
		{
		}, null, null, timerHandle, 1, -1f);
	}

	// Token: 0x0600ADC5 RID: 44485 RVA: 0x0040D04C File Offset: 0x0040B24C
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Schedule(float time, vp_Timer.Callback func, vp_Timer.ArgCallback argFunc, object args, vp_Timer.Handle timerHandle, int iterations, float interval)
	{
		if (func == null && argFunc == null)
		{
			Debug.LogError("Error: (vp_Timer) Aborted event because function is null.");
			return;
		}
		if (vp_Timer.m_MainObject == null)
		{
			vp_Timer.m_MainObject = new GameObject("Timers");
			vp_Timer.m_MainObject.AddComponent<vp_Timer>();
			global::UnityEngine.Object.DontDestroyOnLoad(vp_Timer.m_MainObject);
		}
		time = Mathf.Max(0f, time);
		iterations = Mathf.Max(0, iterations);
		interval = ((interval == -1f) ? time : Mathf.Max(0f, interval));
		vp_Timer.m_NewEvent = null;
		if (vp_Timer.m_Pool.Count > 0)
		{
			vp_Timer.m_NewEvent = vp_Timer.m_Pool[0];
			vp_Timer.m_Pool.Remove(vp_Timer.m_NewEvent);
		}
		else
		{
			vp_Timer.m_NewEvent = new vp_Timer.Event();
		}
		vp_Timer.m_EventCount++;
		vp_Timer.m_NewEvent.Id = vp_Timer.m_EventCount;
		if (func != null)
		{
			vp_Timer.m_NewEvent.Function = func;
		}
		else if (argFunc != null)
		{
			vp_Timer.m_NewEvent.ArgFunction = argFunc;
			vp_Timer.m_NewEvent.Arguments = args;
		}
		vp_Timer.m_NewEvent.StartTime = Time.time;
		vp_Timer.m_NewEvent.DueTime = Time.time + time;
		vp_Timer.m_NewEvent.Iterations = iterations;
		vp_Timer.m_NewEvent.Interval = interval;
		vp_Timer.m_NewEvent.LifeTime = 0f;
		vp_Timer.m_NewEvent.Paused = false;
		vp_Timer.m_Active.Add(vp_Timer.m_NewEvent);
		if (timerHandle != null)
		{
			if (timerHandle.Active)
			{
				timerHandle.Cancel();
			}
			timerHandle.Id = vp_Timer.m_NewEvent.Id;
		}
	}

	// Token: 0x0600ADC6 RID: 44486 RVA: 0x0040D1D5 File Offset: 0x0040B3D5
	[PublicizedFrom(EAccessModifier.Private)]
	public static void Cancel(vp_Timer.Handle handle)
	{
		if (handle == null)
		{
			return;
		}
		if (handle.Active)
		{
			handle.Id = 0;
			return;
		}
	}

	// Token: 0x0600ADC7 RID: 44487 RVA: 0x0040D1EC File Offset: 0x0040B3EC
	public static void CancelAll()
	{
		for (int i = vp_Timer.m_Active.Count - 1; i > -1; i--)
		{
			vp_Timer.m_Active[i].Id = 0;
		}
	}

	// Token: 0x0600ADC8 RID: 44488 RVA: 0x0040D224 File Offset: 0x0040B424
	public static void CancelAll(string methodName)
	{
		for (int i = vp_Timer.m_Active.Count - 1; i > -1; i--)
		{
			if (vp_Timer.m_Active[i].MethodName == methodName)
			{
				vp_Timer.m_Active[i].Id = 0;
			}
		}
	}

	// Token: 0x0600ADC9 RID: 44489 RVA: 0x0040D271 File Offset: 0x0040B471
	public static void DestroyAll()
	{
		vp_Timer.m_Active.Clear();
		vp_Timer.m_Pool.Clear();
	}

	// Token: 0x0600ADCA RID: 44490 RVA: 0x0040D287 File Offset: 0x0040B487
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		SceneManager.sceneLoaded += this.NotifyLevelWasLoaded;
	}

	// Token: 0x0600ADCB RID: 44491 RVA: 0x0040D29A File Offset: 0x0040B49A
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
		SceneManager.sceneLoaded -= this.NotifyLevelWasLoaded;
	}

	// Token: 0x0600ADCC RID: 44492 RVA: 0x0040D2B0 File Offset: 0x0040B4B0
	[PublicizedFrom(EAccessModifier.Private)]
	public void NotifyLevelWasLoaded(Scene scene, LoadSceneMode mode)
	{
		for (int i = vp_Timer.m_Active.Count - 1; i > -1; i--)
		{
			if (vp_Timer.m_Active[i].CancelOnLoad)
			{
				vp_Timer.m_Active[i].Id = 0;
			}
		}
	}

	// Token: 0x0600ADCD RID: 44493 RVA: 0x0040D2F8 File Offset: 0x0040B4F8
	public static vp_Timer.Stats EditorGetStats()
	{
		vp_Timer.Stats stats;
		stats.Created = vp_Timer.m_Active.Count + vp_Timer.m_Pool.Count;
		stats.Inactive = vp_Timer.m_Pool.Count;
		stats.Active = vp_Timer.m_Active.Count;
		return stats;
	}

	// Token: 0x0600ADCE RID: 44494 RVA: 0x0040D344 File Offset: 0x0040B544
	public static string EditorGetMethodInfo(int eventIndex)
	{
		if (eventIndex < 0 || eventIndex > vp_Timer.m_Active.Count - 1)
		{
			return "Argument out of range.";
		}
		return vp_Timer.m_Active[eventIndex].MethodInfo;
	}

	// Token: 0x0600ADCF RID: 44495 RVA: 0x0040D36F File Offset: 0x0040B56F
	public static int EditorGetMethodId(int eventIndex)
	{
		if (eventIndex < 0 || eventIndex > vp_Timer.m_Active.Count - 1)
		{
			return 0;
		}
		return vp_Timer.m_Active[eventIndex].Id;
	}

	// Token: 0x04008089 RID: 32905
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static GameObject m_MainObject = null;

	// Token: 0x0400808A RID: 32906
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static List<vp_Timer.Event> m_Active = new List<vp_Timer.Event>();

	// Token: 0x0400808B RID: 32907
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static List<vp_Timer.Event> m_Pool = new List<vp_Timer.Event>();

	// Token: 0x0400808C RID: 32908
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static vp_Timer.Event m_NewEvent = null;

	// Token: 0x0400808D RID: 32909
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static int m_EventCount = 0;

	// Token: 0x0400808E RID: 32910
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static int m_EventBatch = 0;

	// Token: 0x0400808F RID: 32911
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static int m_EventIterator = 0;

	// Token: 0x04008090 RID: 32912
	public static int MaxEventsPerFrame = 500;

	// Token: 0x020015C5 RID: 5573
	// (Invoke) Token: 0x0600ADD3 RID: 44499
	public delegate void Callback();

	// Token: 0x020015C6 RID: 5574
	// (Invoke) Token: 0x0600ADD7 RID: 44503
	public delegate void ArgCallback(object args);

	// Token: 0x020015C7 RID: 5575
	public struct Stats
	{
		// Token: 0x04008091 RID: 32913
		public int Created;

		// Token: 0x04008092 RID: 32914
		public int Inactive;

		// Token: 0x04008093 RID: 32915
		public int Active;
	}

	// Token: 0x020015C8 RID: 5576
	[PublicizedFrom(EAccessModifier.Private)]
	public class Event
	{
		// Token: 0x0600ADDA RID: 44506 RVA: 0x0040D3D4 File Offset: 0x0040B5D4
		public void Execute()
		{
			if (this.Id == 0 || this.DueTime == 0f)
			{
				this.Recycle();
				return;
			}
			if (this.Function != null)
			{
				this.Function();
			}
			else
			{
				if (this.ArgFunction == null)
				{
					this.Error("Aborted event because function is null.");
					this.Recycle();
					return;
				}
				this.ArgFunction(this.Arguments);
			}
			if (this.Iterations > 0)
			{
				this.Iterations--;
				if (this.Iterations < 1)
				{
					this.Recycle();
					return;
				}
			}
			this.DueTime = Time.time + this.Interval;
		}

		// Token: 0x0600ADDB RID: 44507 RVA: 0x0040D478 File Offset: 0x0040B678
		[PublicizedFrom(EAccessModifier.Private)]
		public void Recycle()
		{
			this.Id = 0;
			this.DueTime = 0f;
			this.StartTime = 0f;
			this.CancelOnLoad = true;
			this.Function = null;
			this.ArgFunction = null;
			this.Arguments = null;
			if (vp_Timer.m_Active.Remove(this))
			{
				vp_Timer.m_Pool.Add(this);
			}
		}

		// Token: 0x0600ADDC RID: 44508 RVA: 0x0040D4D6 File Offset: 0x0040B6D6
		[PublicizedFrom(EAccessModifier.Private)]
		public void Destroy()
		{
			vp_Timer.m_Active.Remove(this);
			vp_Timer.m_Pool.Remove(this);
		}

		// Token: 0x0600ADDD RID: 44509 RVA: 0x0040D4F0 File Offset: 0x0040B6F0
		[PublicizedFrom(EAccessModifier.Private)]
		public void Error(string message)
		{
			Debug.LogError("Error: (" + ((this != null) ? this.ToString() : null) + ") " + message);
		}

		// Token: 0x17001444 RID: 5188
		// (get) Token: 0x0600ADDE RID: 44510 RVA: 0x0040D514 File Offset: 0x0040B714
		public string MethodName
		{
			get
			{
				if (this.Function != null)
				{
					if (this.Function.Method != null)
					{
						if (this.Function.Method.Name[0] == '<')
						{
							return "delegate";
						}
						return this.Function.Method.Name;
					}
				}
				else if (this.ArgFunction != null && this.ArgFunction.Method != null)
				{
					if (this.ArgFunction.Method.Name[0] == '<')
					{
						return "delegate";
					}
					return this.ArgFunction.Method.Name;
				}
				return null;
			}
		}

		// Token: 0x17001445 RID: 5189
		// (get) Token: 0x0600ADDF RID: 44511 RVA: 0x0040D5BC File Offset: 0x0040B7BC
		public string MethodInfo
		{
			get
			{
				string text = this.MethodName;
				if (!string.IsNullOrEmpty(text))
				{
					text += "(";
					if (this.Arguments != null)
					{
						if (this.Arguments.GetType().IsArray)
						{
							object[] array = (object[])this.Arguments;
							foreach (object obj in array)
							{
								text += obj.ToString();
								if (Array.IndexOf<object>(array, obj) < array.Length - 1)
								{
									text += ", ";
								}
							}
						}
						else
						{
							string text2 = text;
							object arguments = this.Arguments;
							text = text2 + ((arguments != null) ? arguments.ToString() : null);
						}
					}
					text += ")";
				}
				else
				{
					text = "(function = null)";
				}
				return text;
			}
		}

		// Token: 0x04008094 RID: 32916
		public int Id;

		// Token: 0x04008095 RID: 32917
		public vp_Timer.Callback Function;

		// Token: 0x04008096 RID: 32918
		public vp_Timer.ArgCallback ArgFunction;

		// Token: 0x04008097 RID: 32919
		public object Arguments;

		// Token: 0x04008098 RID: 32920
		public int Iterations = 1;

		// Token: 0x04008099 RID: 32921
		public float Interval = -1f;

		// Token: 0x0400809A RID: 32922
		public float DueTime;

		// Token: 0x0400809B RID: 32923
		public float StartTime;

		// Token: 0x0400809C RID: 32924
		public float LifeTime;

		// Token: 0x0400809D RID: 32925
		public bool Paused;

		// Token: 0x0400809E RID: 32926
		public bool CancelOnLoad = true;
	}

	// Token: 0x020015C9 RID: 5577
	public class Handle
	{
		// Token: 0x17001446 RID: 5190
		// (get) Token: 0x0600ADE1 RID: 44513 RVA: 0x0040D69C File Offset: 0x0040B89C
		// (set) Token: 0x0600ADE2 RID: 44514 RVA: 0x0040D6B3 File Offset: 0x0040B8B3
		public bool Paused
		{
			get
			{
				return this.Active && this.m_Event.Paused;
			}
			set
			{
				if (this.Active)
				{
					this.m_Event.Paused = value;
				}
			}
		}

		// Token: 0x17001447 RID: 5191
		// (get) Token: 0x0600ADE3 RID: 44515 RVA: 0x0040D6C9 File Offset: 0x0040B8C9
		public float TimeOfInitiation
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.StartTime;
				}
				return 0f;
			}
		}

		// Token: 0x17001448 RID: 5192
		// (get) Token: 0x0600ADE4 RID: 44516 RVA: 0x0040D6E4 File Offset: 0x0040B8E4
		public float TimeOfFirstIteration
		{
			get
			{
				if (this.Active)
				{
					return this.m_FirstDueTime;
				}
				return 0f;
			}
		}

		// Token: 0x17001449 RID: 5193
		// (get) Token: 0x0600ADE5 RID: 44517 RVA: 0x0040D6FA File Offset: 0x0040B8FA
		public float TimeOfNextIteration
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.DueTime;
				}
				return 0f;
			}
		}

		// Token: 0x1700144A RID: 5194
		// (get) Token: 0x0600ADE6 RID: 44518 RVA: 0x0040D715 File Offset: 0x0040B915
		public float TimeOfLastIteration
		{
			get
			{
				if (this.Active)
				{
					return Time.time + this.DurationLeft;
				}
				return 0f;
			}
		}

		// Token: 0x1700144B RID: 5195
		// (get) Token: 0x0600ADE7 RID: 44519 RVA: 0x0040D731 File Offset: 0x0040B931
		public float Delay
		{
			get
			{
				return Mathf.Round((this.m_FirstDueTime - this.TimeOfInitiation) * 1000f) / 1000f;
			}
		}

		// Token: 0x1700144C RID: 5196
		// (get) Token: 0x0600ADE8 RID: 44520 RVA: 0x0040D751 File Offset: 0x0040B951
		public float Interval
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.Interval;
				}
				return 0f;
			}
		}

		// Token: 0x1700144D RID: 5197
		// (get) Token: 0x0600ADE9 RID: 44521 RVA: 0x0040D76C File Offset: 0x0040B96C
		public float TimeUntilNextIteration
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.DueTime - Time.time;
				}
				return 0f;
			}
		}

		// Token: 0x1700144E RID: 5198
		// (get) Token: 0x0600ADEA RID: 44522 RVA: 0x0040D78D File Offset: 0x0040B98D
		public float DurationLeft
		{
			get
			{
				if (this.Active)
				{
					return this.TimeUntilNextIteration + (float)(this.m_Event.Iterations - 1) * this.m_Event.Interval;
				}
				return 0f;
			}
		}

		// Token: 0x1700144F RID: 5199
		// (get) Token: 0x0600ADEB RID: 44523 RVA: 0x0040D7BE File Offset: 0x0040B9BE
		public float DurationTotal
		{
			get
			{
				if (this.Active)
				{
					return this.Delay + (float)this.m_StartIterations * ((this.m_StartIterations > 1) ? this.Interval : 0f);
				}
				return 0f;
			}
		}

		// Token: 0x17001450 RID: 5200
		// (get) Token: 0x0600ADEC RID: 44524 RVA: 0x0040D7F3 File Offset: 0x0040B9F3
		public float Duration
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.LifeTime;
				}
				return 0f;
			}
		}

		// Token: 0x17001451 RID: 5201
		// (get) Token: 0x0600ADED RID: 44525 RVA: 0x0040D80E File Offset: 0x0040BA0E
		public int IterationsTotal
		{
			get
			{
				return this.m_StartIterations;
			}
		}

		// Token: 0x17001452 RID: 5202
		// (get) Token: 0x0600ADEE RID: 44526 RVA: 0x0040D816 File Offset: 0x0040BA16
		public int IterationsLeft
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.Iterations;
				}
				return 0;
			}
		}

		// Token: 0x17001453 RID: 5203
		// (get) Token: 0x0600ADEF RID: 44527 RVA: 0x0040D82D File Offset: 0x0040BA2D
		// (set) Token: 0x0600ADF0 RID: 44528 RVA: 0x0040D838 File Offset: 0x0040BA38
		public int Id
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
				if (this.m_Id == 0)
				{
					this.m_Event.DueTime = 0f;
					return;
				}
				this.m_Event = null;
				for (int i = vp_Timer.m_Active.Count - 1; i > -1; i--)
				{
					if (vp_Timer.m_Active[i].Id == this.m_Id)
					{
						this.m_Event = vp_Timer.m_Active[i];
						break;
					}
				}
				if (this.m_Event == null)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Error: (",
						(this != null) ? this.ToString() : null,
						") Failed to assign event with Id '",
						this.m_Id.ToString(),
						"'."
					}));
				}
				this.m_StartIterations = this.m_Event.Iterations;
				this.m_FirstDueTime = this.m_Event.DueTime;
			}
		}

		// Token: 0x17001454 RID: 5204
		// (get) Token: 0x0600ADF1 RID: 44529 RVA: 0x0040D91E File Offset: 0x0040BB1E
		public bool Active
		{
			get
			{
				return this.m_Event != null && this.Id != 0 && this.m_Event.Id != 0 && this.m_Event.Id == this.Id;
			}
		}

		// Token: 0x17001455 RID: 5205
		// (get) Token: 0x0600ADF2 RID: 44530 RVA: 0x0040D952 File Offset: 0x0040BB52
		public string MethodName
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.MethodName;
				}
				return "";
			}
		}

		// Token: 0x17001456 RID: 5206
		// (get) Token: 0x0600ADF3 RID: 44531 RVA: 0x0040D96D File Offset: 0x0040BB6D
		public string MethodInfo
		{
			get
			{
				if (this.Active)
				{
					return this.m_Event.MethodInfo;
				}
				return "";
			}
		}

		// Token: 0x17001457 RID: 5207
		// (get) Token: 0x0600ADF4 RID: 44532 RVA: 0x0040D988 File Offset: 0x0040BB88
		// (set) Token: 0x0600ADF5 RID: 44533 RVA: 0x0040D99F File Offset: 0x0040BB9F
		public bool CancelOnLoad
		{
			get
			{
				return !this.Active || this.m_Event.CancelOnLoad;
			}
			set
			{
				if (this.Active)
				{
					this.m_Event.CancelOnLoad = value;
					return;
				}
				Debug.LogWarning("Warning: (" + ((this != null) ? this.ToString() : null) + ") Tried to set CancelOnLoad on inactive timer handle.");
			}
		}

		// Token: 0x0600ADF6 RID: 44534 RVA: 0x0040D9D7 File Offset: 0x0040BBD7
		public void Cancel()
		{
			vp_Timer.Cancel(this);
		}

		// Token: 0x0600ADF7 RID: 44535 RVA: 0x0040D9DF File Offset: 0x0040BBDF
		public void Execute()
		{
			this.m_Event.DueTime = Time.time;
		}

		// Token: 0x0400809F RID: 32927
		[PublicizedFrom(EAccessModifier.Private)]
		public vp_Timer.Event m_Event;

		// Token: 0x040080A0 RID: 32928
		[PublicizedFrom(EAccessModifier.Private)]
		public int m_Id;

		// Token: 0x040080A1 RID: 32929
		[PublicizedFrom(EAccessModifier.Private)]
		public int m_StartIterations = 1;

		// Token: 0x040080A2 RID: 32930
		[PublicizedFrom(EAccessModifier.Private)]
		public float m_FirstDueTime;
	}
}
