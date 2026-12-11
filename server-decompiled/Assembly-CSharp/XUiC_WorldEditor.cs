using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000E68 RID: 3688
[Preserve]
public class XUiC_WorldEditor : XUiC_EditingToolsDialogBase
{
	// Token: 0x17000CDF RID: 3295
	// (get) Token: 0x060070E2 RID: 28898 RVA: 0x002BAFF4 File Offset: 0x002B91F4
	[XuiXmlBinding("startable")]
	public bool Startable
	{
		[PublicizedFrom(EAccessModifier.Private)]
		get
		{
			XUiC_WorldList xuiC_WorldList = this.worldList;
			return xuiC_WorldList != null && xuiC_WorldList.SelectedEntryIndex >= 0;
		}
	}

	// Token: 0x060070E3 RID: 28899 RVA: 0x002BB00D File Offset: 0x002B920D
	public override void Init()
	{
		base.Init();
		XUiC_WorldEditor.ID = base.WindowGroup.Id;
	}

	// Token: 0x060070E4 RID: 28900 RVA: 0x002BB028 File Offset: 0x002B9228
	public override void OnOpen()
	{
		base.OnOpen();
		this.worldList.SetUserDataStorageTypeFilter(new UserDataStorageType[1]);
		this.worldList.RebuildList(false);
		if (string.IsNullOrEmpty(GamePrefs.GetString(EnumGamePrefs.GameWorld)) || !this.worldList.SelectByName(GamePrefs.GetString(EnumGamePrefs.GameWorld)))
		{
			this.worldList.SelectedEntryIndex = 0;
		}
	}

	// Token: 0x060070E5 RID: 28901 RVA: 0x002BB088 File Offset: 0x002B9288
	public override void Update(float _dt)
	{
		base.Update(_dt);
		base.handleDirtyUpdateDefault();
		if (XUiUtils.HotkeysAllowedFor(this.viewComponent ?? this.children[0].ViewComponent, false) && this.xui.playerUI.playerInput.GUIActions.Apply.WasReleased)
		{
			this.BtnStart_OnPressed(this, 0);
		}
	}

	// Token: 0x060070E6 RID: 28902 RVA: 0x0008ACDD File Offset: 0x00088EDD
	[XuiBindEvent("SelectionChanged", "worldList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void WorldList_SelectionChanged(XUiC_List<XUiC_WorldList.WorldListEntry> _list, XUiC_WorldList.WorldListEntry _previousEntry, XUiC_WorldList.WorldListEntry _newEntry)
	{
		this.IsDirty = true;
	}

	// Token: 0x060070E7 RID: 28903 RVA: 0x002BB0EF File Offset: 0x002B92EF
	[XuiBindEvent("ListEntryDoubleClicked", "worldList")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void WorldList_OnEntryDoubleClicked(XUiC_List<XUiC_WorldList.WorldListEntry> _list, XUiC_WorldList.WorldListEntry _entry)
	{
		if (this.worldList.SelectedEntryIndex >= 0)
		{
			this.BtnStart_OnPressed(this, -1);
		}
	}

	// Token: 0x060070E8 RID: 28904 RVA: 0x002BB107 File Offset: 0x002B9307
	[XuiBindEvent("OnPress", "btnDataManagement")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnDataManagement_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_DataManagement.OpenDataManagementWindow(this, new Action(this.OnDataManagementWindowClosed));
	}

	// Token: 0x060070E9 RID: 28905 RVA: 0x002BB11B File Offset: 0x002B931B
	[XuiBindEvent("OnPress", "btnCreate")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnCreateManagement_OnPressed(XUiController _sender, int _mouseButton)
	{
		XUiC_WorldEditorCreateWorld.Open(this);
	}

	// Token: 0x060070EA RID: 28906 RVA: 0x002BB123 File Offset: 0x002B9323
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDataManagementWindowClosed()
	{
		this.worldList.RebuildList(false);
	}

	// Token: 0x060070EB RID: 28907 RVA: 0x002BB134 File Offset: 0x002B9334
	[XuiBindEvent("OnPress", "btnStart")]
	[PublicizedFrom(EAccessModifier.Private)]
	public void BtnStart_OnPressed(XUiController _sender, int _mouseButton)
	{
		if (!this.btnStart.ViewComponent.Enabled)
		{
			return;
		}
		new GameModeEditWorld().ResetGamePrefs();
		PathAbstractions.AbstractedLocation selectedWorld = this.worldList.SelectedEntryData.Location;
		GamePrefs.Set(EnumGamePrefs.GameWorld, selectedWorld.Name);
		if (XUiC_WorldEditor.canSaveWorldIn(selectedWorld))
		{
			this.StartEditor();
			return;
		}
		string text = selectedWorld.Name + "_UserCopy";
		PathAbstractions.AbstractedLocation newLocation = XUiC_WorldEditor.LocationForNewWorld(text);
		int num = 0;
		while (newLocation.Exists())
		{
			string name = selectedWorld.Name;
			string text2 = "_UserCopy";
			int num2;
			num = (num2 = num + 1);
			text = name + text2 + num2.ToString();
			newLocation = XUiC_WorldEditor.LocationForNewWorld(text);
		}
		GamePrefs.Set(EnumGamePrefs.GameWorld, text);
		XUiC_MessageBoxWindowGroup.ShowOkCancel(this.xui, Localization.Get("xuiCreateWorldCanNotEditWorldInGameFolderTitle", false, null), string.Format(Localization.Get("xuiCreateWorldCanNotEditWorldInGameFolderText", false, null), GameIO.GetOsStylePath(newLocation.FullPath)), "", delegate
		{
			Log.Out(string.Concat(new string[] { "Will copy the world from '", selectedWorld.FullPath, "' to '", newLocation.FullPath, "' for editing." }));
			GameIO.CopyDirectory(selectedWorld.FullPath, newLocation.FullPath);
			this.StartEditor();
		}, delegate
		{
			this.xui.playerUI.windowManager.Open(this.windowGroup, true);
		}, false, true, false);
	}

	// Token: 0x060070EC RID: 28908 RVA: 0x002BB26C File Offset: 0x002B946C
	public void StartEditor()
	{
		GamePrefs.Set(EnumGamePrefs.GameMode, GameModeEditWorld.TypeName);
		GamePrefs.Set(EnumGamePrefs.GameName, "WorldEditor");
		GamePrefs.Set(EnumGamePrefs.GameSaveStorageType, 0);
		this.xui.playerUI.windowManager.Close(this.windowGroup, false);
		NetworkConnectionError networkConnectionError = SingletonMonoBehaviour<ConnectionManager>.Instance.StartServers(GamePrefs.GetString(EnumGamePrefs.ServerPassword), false);
		if (networkConnectionError != NetworkConnectionError.NoError)
		{
			XUiC_MessageBoxWindowGroup.ShowNetworkError(this.xui, networkConnectionError, false);
		}
	}

	// Token: 0x060070ED RID: 28909 RVA: 0x002BB2DC File Offset: 0x002B94DC
	public static PathAbstractions.AbstractedLocation LocationForNewWorld(string _name)
	{
		PathAbstractions.EAbstractedLocationType eabstractedLocationType = PathAbstractions.EAbstractedLocationType.UserDataPath;
		return PathAbstractions.WorldsSearchPaths.BuildLocation(eabstractedLocationType, null, _name, null, new UserDataStorageType?(UserDataStorageType.DeviceLocal)).Value;
	}

	// Token: 0x060070EE RID: 28910 RVA: 0x001AAC28 File Offset: 0x001A8E28
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool canSaveWorldIn(PathAbstractions.AbstractedLocation _location)
	{
		return _location.Type != PathAbstractions.EAbstractedLocationType.GameData;
	}

	// Token: 0x0400557D RID: 21885
	public static string ID = "";

	// Token: 0x0400557E RID: 21886
	[PublicizedFrom(EAccessModifier.Private)]
	public const UserDataStorageType AllowedUserDataStorageType = UserDataStorageType.DeviceLocal;

	// Token: 0x0400557F RID: 21887
	[XuiBindComponent("btnDataManagement", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnDataManagement;

	// Token: 0x04005580 RID: 21888
	[XuiBindComponent("btnStart", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnStart;

	// Token: 0x04005581 RID: 21889
	[XuiBindComponent("btnCreate", true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_Button btnCreate;

	// Token: 0x04005582 RID: 21890
	[XuiBindComponent(true)]
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly XUiC_WorldList worldList;
}
