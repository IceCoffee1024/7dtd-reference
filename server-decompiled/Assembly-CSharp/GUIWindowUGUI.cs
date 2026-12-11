using System;
using UnityEngine;

// Token: 0x02001257 RID: 4695
public abstract class GUIWindowUGUI : GUIWindow
{
	// Token: 0x170011F1 RID: 4593
	// (get) Token: 0x06009591 RID: 38289
	public abstract string UIPrefabPath { get; }

	// Token: 0x06009592 RID: 38290 RVA: 0x0038AD50 File Offset: 0x00388F50
	public GUIWindowUGUI(string _id)
		: base(_id)
	{
		this.uiPrefab = DataLoader.LoadAsset<GameObject>(this.UIPrefabPath, false);
		this.canvas = global::UnityEngine.Object.Instantiate<GameObject>(this.uiPrefab).GetComponent<Canvas>();
		this.canvas.gameObject.SetActive(false);
	}

	// Token: 0x06009593 RID: 38291 RVA: 0x0038AD9D File Offset: 0x00388F9D
	public override void OnOpen()
	{
		base.OnOpen();
		if (ThreadManager.IsMainThread())
		{
			this.canvas.gameObject.SetActive(true);
			return;
		}
		this.shouldOpen = true;
	}

	// Token: 0x06009594 RID: 38292 RVA: 0x0038ADC5 File Offset: 0x00388FC5
	public override void Update()
	{
		if (this.shouldOpen && !this.canvas.gameObject.activeSelf)
		{
			this.canvas.gameObject.SetActive(true);
			this.shouldOpen = false;
		}
	}

	// Token: 0x06009595 RID: 38293 RVA: 0x0038ADF9 File Offset: 0x00388FF9
	public override void OnClose()
	{
		base.OnClose();
		this.canvas.gameObject.SetActive(false);
	}

	// Token: 0x06009596 RID: 38294 RVA: 0x0038AE12 File Offset: 0x00389012
	public override void Cleanup()
	{
		global::UnityEngine.Object.Destroy(this.canvas.gameObject);
		this.uiPrefab = null;
	}

	// Token: 0x04007008 RID: 28680
	[PublicizedFrom(EAccessModifier.Protected)]
	public GameObject uiPrefab;

	// Token: 0x04007009 RID: 28681
	[PublicizedFrom(EAccessModifier.Protected)]
	public Canvas canvas;

	// Token: 0x0400700A RID: 28682
	[PublicizedFrom(EAccessModifier.Private)]
	public bool shouldOpen;
}
