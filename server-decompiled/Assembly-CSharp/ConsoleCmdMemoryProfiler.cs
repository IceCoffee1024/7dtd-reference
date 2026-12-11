using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200024B RID: 587
[Preserve]
public class ConsoleCmdMemoryProfiler : ConsoleCmdAbstract
{
	// Token: 0x170001B4 RID: 436
	// (get) Token: 0x06001181 RID: 4481 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool AllowedInMainMenu
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0006F074 File Offset: 0x0006D274
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "memprofile", "mprof" };
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0006F08C File Offset: 0x0006D28C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Toggles screen Memory Profiler UI";
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0006F094 File Offset: 0x0006D294
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		UnityMemoryProfilerLabel[] array2;
		if (!this.enabled)
		{
			this.enabled = true;
			UnityMemoryProfilerLabel[] array = global::UnityEngine.Object.FindObjectsByType<UnityMemoryProfilerLabel>(FindObjectsSortMode.None);
			if (array == null || array.Length == 0)
			{
				global::UnityEngine.Object @object = Resources.Load("GUI/Prefabs/Debug_ProfilerLabel");
				using (List<UIRoot>.Enumerator enumerator = UIRoot.list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						UIRoot uiroot = enumerator.Current;
						Transform transform = uiroot.gameObject.transform;
						if (uiroot.gameObject.GetComponentInChildren<UIAnchor>() != null)
						{
							transform = uiroot.gameObject.GetComponentInChildren<UIAnchor>().transform;
						}
						global::UnityEngine.Object.Instantiate(@object, transform);
					}
					return;
				}
			}
			array2 = global::UnityEngine.Object.FindObjectsByType<UnityMemoryProfilerLabel>(FindObjectsSortMode.None);
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].gameObject.SetActive(true);
			}
			return;
		}
		this.enabled = false;
		array2 = global::UnityEngine.Object.FindObjectsByType<UnityMemoryProfilerLabel>(FindObjectsSortMode.None);
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].gameObject.SetActive(false);
		}
	}

	// Token: 0x04000CE8 RID: 3304
	[PublicizedFrom(EAccessModifier.Private)]
	public bool enabled;
}
