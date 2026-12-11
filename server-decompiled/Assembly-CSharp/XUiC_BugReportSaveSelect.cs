using System;
using UnityEngine.Scripting;

// Token: 0x02000E0B RID: 3595
[Preserve]
public class XUiC_BugReportSaveSelect : XUiController
{
	// Token: 0x06006D79 RID: 28025 RVA: 0x002AD2F4 File Offset: 0x002AB4F4
	public override void Init()
	{
		base.Init();
		this.List = base.GetChildByType<XUiC_BugReportSavesList>();
	}

	// Token: 0x06006D7A RID: 28026 RVA: 0x002AD308 File Offset: 0x002AB508
	public override void OnOpen()
	{
		base.OnOpen();
		this.rebuildList();
	}

	// Token: 0x06006D7B RID: 28027 RVA: 0x002AD316 File Offset: 0x002AB516
	[PublicizedFrom(EAccessModifier.Private)]
	public void rebuildList()
	{
		this.List.RebuildList(SaveInfoProvider.Instance.SaveEntryInfos, false);
	}

	// Token: 0x040053B6 RID: 21430
	public XUiC_BugReportSavesList List;
}
