using System;
using UnityEngine.Scripting;

// Token: 0x02001091 RID: 4241
[Preserve]
public class XUiC_SpawnBlockEditor : XUiController
{
	// Token: 0x0600867E RID: 34430 RVA: 0x00337AD0 File Offset: 0x00335CD0
	public override void Init()
	{
		base.Init();
		XUiC_SpawnBlockEditor.ID = base.WindowGroup.Id;
		this.list = base.GetChildByType<XUiC_StringList>();
		XUiC_SimpleButton xuiC_SimpleButton = base.GetChildById("btnOk") as XUiC_SimpleButton;
		if (xuiC_SimpleButton != null)
		{
			xuiC_SimpleButton.OnPressed += this.BtnOk_OnPressed;
		}
		XUiC_SimpleButton xuiC_SimpleButton2 = base.GetChildById("btnCancel") as XUiC_SimpleButton;
		if (xuiC_SimpleButton2 != null)
		{
			xuiC_SimpleButton2.OnPressed += delegate(XUiController _, int _)
			{
				this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
			};
		}
	}

	// Token: 0x0600867F RID: 34431 RVA: 0x00337B4C File Offset: 0x00335D4C
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnOk_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_StringList.Entry selectedEntryData = this.list.SelectedEntryData;
		if (selectedEntryData == null)
		{
			return;
		}
		BlockValue block = GameManager.Instance.World.GetBlock(this.blockPos);
		block.meta = (byte)selectedEntryData.Tag;
		GameManager.Instance.World.SetBlockRPC(this.blockPos, block);
		this.xui.playerUI.windowManager.Close(base.WindowGroup, false);
	}

	// Token: 0x06008680 RID: 34432 RVA: 0x00337BC8 File Offset: 0x00335DC8
	[PublicizedFrom(EAccessModifier.Private)]
	public void setBlock(Vector3i _blockPos, BlockValue _blockValue, BlockSpawnEntity _block)
	{
		string[] spawnClasses = _block.spawnClasses;
		this.blockPos = _blockPos;
		this.list.ClearList();
		byte b = 0;
		while ((int)b < spawnClasses.Length)
		{
			this.list.AddEntry(spawnClasses[(int)b], b);
			b += 1;
		}
		this.list.SortList();
		this.list.RebuildList(false);
		byte meta = _blockValue.meta;
		if ((int)meta < spawnClasses.Length)
		{
			this.list.SelectByString(spawnClasses[(int)meta]);
		}
	}

	// Token: 0x06008681 RID: 34433 RVA: 0x00337C45 File Offset: 0x00335E45
	public static void Open(LocalPlayerUI _playerUi, Vector3i _blockPos, BlockValue _blockValue, BlockSpawnEntity _block)
	{
		XUiC_SpawnBlockEditor childByType = _playerUi.xui.FindWindowGroupByName(XUiC_SpawnBlockEditor.ID).GetChildByType<XUiC_SpawnBlockEditor>();
		_playerUi.windowManager.Open(XUiC_SpawnBlockEditor.ID, true);
		childByType.setBlock(_blockPos, _blockValue, _block);
	}

	// Token: 0x04006407 RID: 25607
	public static string ID = "";

	// Token: 0x04006408 RID: 25608
	[PublicizedFrom(EAccessModifier.Private)]
	public XUiC_StringList list;

	// Token: 0x04006409 RID: 25609
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3i blockPos;
}
