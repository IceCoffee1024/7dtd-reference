using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001250 RID: 4688
public class GUIWindowConsoleComponents : MonoBehaviour
{
	// Token: 0x0600954D RID: 38221 RVA: 0x0038919D File Offset: 0x0038739D
	[PublicizedFrom(EAccessModifier.Private)]
	public void Awake()
	{
		this.buttonPrompts = new List<GUIButtonPrompt>(base.GetComponentsInChildren<GUIButtonPrompt>());
	}

	// Token: 0x0600954E RID: 38222 RVA: 0x003891B0 File Offset: 0x003873B0
	public void RefreshButtonPrompts()
	{
		foreach (GUIButtonPrompt guibuttonPrompt in this.buttonPrompts)
		{
			guibuttonPrompt.RefreshIcon();
		}
	}

	// Token: 0x04006FD8 RID: 28632
	public ScrollRect scrollRect;

	// Token: 0x04006FD9 RID: 28633
	public Transform contentRect;

	// Token: 0x04006FDA RID: 28634
	public InputField commandField;

	// Token: 0x04006FDB RID: 28635
	public Button closeButton;

	// Token: 0x04006FDC RID: 28636
	public Button openLogsButton;

	// Token: 0x04006FDD RID: 28637
	public GameObject controllerPrompts;

	// Token: 0x04006FDE RID: 28638
	public GameObject consoleLinePrefab;

	// Token: 0x04006FDF RID: 28639
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public List<GUIButtonPrompt> buttonPrompts;
}
