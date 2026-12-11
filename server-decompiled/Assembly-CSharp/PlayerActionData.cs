using System;

// Token: 0x02000560 RID: 1376
public class PlayerActionData
{
	// Token: 0x04002271 RID: 8817
	public static readonly PlayerActionData.ActionTab TabMovement = new PlayerActionData.ActionTab("inpTabPlayerControl", 0);

	// Token: 0x04002272 RID: 8818
	public static readonly PlayerActionData.ActionTab TabToolbelt = new PlayerActionData.ActionTab("inpTabToolbelt", 10);

	// Token: 0x04002273 RID: 8819
	public static readonly PlayerActionData.ActionTab TabVehicle = new PlayerActionData.ActionTab("inpTabVehicle", 15);

	// Token: 0x04002274 RID: 8820
	public static readonly PlayerActionData.ActionTab TabMenus = new PlayerActionData.ActionTab("inpTabMenus", 20);

	// Token: 0x04002275 RID: 8821
	public static readonly PlayerActionData.ActionTab TabUi = new PlayerActionData.ActionTab("inpTabUi", 30);

	// Token: 0x04002276 RID: 8822
	public static readonly PlayerActionData.ActionTab TabOther = new PlayerActionData.ActionTab("inpTabOther", 40);

	// Token: 0x04002277 RID: 8823
	public static readonly PlayerActionData.ActionTab TabEdit = new PlayerActionData.ActionTab("inpTabEdit", 50);

	// Token: 0x04002278 RID: 8824
	public static readonly PlayerActionData.ActionTab TabGlobal = new PlayerActionData.ActionTab("inpTabGlobal", 60);

	// Token: 0x04002279 RID: 8825
	public static readonly PlayerActionData.ActionGroup GroupPlayerControl = new PlayerActionData.ActionGroup("inpGrpPlayerControlName", null, 0, PlayerActionData.TabMovement);

	// Token: 0x0400227A RID: 8826
	public static readonly PlayerActionData.ActionGroup GroupToolbelt = new PlayerActionData.ActionGroup("inpGrpToolbeltName", null, 10, PlayerActionData.TabToolbelt);

	// Token: 0x0400227B RID: 8827
	public static readonly PlayerActionData.ActionGroup GroupVehicle = new PlayerActionData.ActionGroup("inpGrpVehicleName", null, 15, PlayerActionData.TabVehicle);

	// Token: 0x0400227C RID: 8828
	public static readonly PlayerActionData.ActionGroup GroupMenu = new PlayerActionData.ActionGroup("inpGrpMenuName", null, 20, PlayerActionData.TabMenus);

	// Token: 0x0400227D RID: 8829
	public static readonly PlayerActionData.ActionGroup GroupDialogs = new PlayerActionData.ActionGroup("inpGrpDialogsName", null, 30, PlayerActionData.TabMenus);

	// Token: 0x0400227E RID: 8830
	public static readonly PlayerActionData.ActionGroup GroupUI = new PlayerActionData.ActionGroup("inpGrpUiName", null, 40, PlayerActionData.TabUi);

	// Token: 0x0400227F RID: 8831
	public static readonly PlayerActionData.ActionGroup GroupMp = new PlayerActionData.ActionGroup("inpGrpMpName", null, 50, PlayerActionData.TabOther);

	// Token: 0x04002280 RID: 8832
	public static readonly PlayerActionData.ActionGroup GroupAdmin = new PlayerActionData.ActionGroup("inpGrpAdminName", null, 60, PlayerActionData.TabOther);

	// Token: 0x04002281 RID: 8833
	public static readonly PlayerActionData.ActionGroup GroupGlobalFunctions = new PlayerActionData.ActionGroup("inpGrpGlobalFunctionsName", null, 80, PlayerActionData.TabGlobal);

	// Token: 0x04002282 RID: 8834
	public static readonly PlayerActionData.ActionGroup GroupDebugFunctions = new PlayerActionData.ActionGroup("inpGrpDebugFunctionsName", null, 100, PlayerActionData.TabGlobal);

	// Token: 0x04002283 RID: 8835
	public static readonly PlayerActionData.ActionGroup GroupEditCamera = new PlayerActionData.ActionGroup("inpGrpCameraName", null, 20, PlayerActionData.TabEdit);

	// Token: 0x04002284 RID: 8836
	public static readonly PlayerActionData.ActionGroup GroupEditSelection = new PlayerActionData.ActionGroup("inpGrpSelectionName", null, 40, PlayerActionData.TabEdit);

	// Token: 0x04002285 RID: 8837
	public static readonly PlayerActionData.ActionGroup GroupEditOther = new PlayerActionData.ActionGroup("inpGrpOtherName", null, 60, PlayerActionData.TabEdit);

	// Token: 0x02000561 RID: 1377
	public enum EAppliesToInputType
	{
		// Token: 0x04002287 RID: 8839
		None,
		// Token: 0x04002288 RID: 8840
		KbdMouseOnly,
		// Token: 0x04002289 RID: 8841
		ControllerOnly,
		// Token: 0x0400228A RID: 8842
		Both
	}

	// Token: 0x02000562 RID: 1378
	public class ActionSetUserData
	{
		// Token: 0x06002CB8 RID: 11448 RVA: 0x0011C1F2 File Offset: 0x0011A3F2
		public ActionSetUserData(params PlayerActionsBase[] _bindingsConflictWithSet)
		{
			this.bindingsConflictWithSet = _bindingsConflictWithSet;
		}

		// Token: 0x0400228B RID: 8843
		public readonly PlayerActionsBase[] bindingsConflictWithSet;
	}

	// Token: 0x02000563 RID: 1379
	public class ActionTab : IComparable<PlayerActionData.ActionTab>
	{
		// Token: 0x06002CB9 RID: 11449 RVA: 0x0011C201 File Offset: 0x0011A401
		public ActionTab(string _tabNameKey, int _tabPriority)
		{
			this.tabNameKey = _tabNameKey;
			this.tabPriority = _tabPriority;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x0011C218 File Offset: 0x0011A418
		public int CompareTo(PlayerActionData.ActionTab _other)
		{
			return this.tabPriority.CompareTo(_other.tabPriority);
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06002CBB RID: 11451 RVA: 0x0011C239 File Offset: 0x0011A439
		public string LocalizedName
		{
			get
			{
				return Localization.Get(this.tabNameKey, false, null);
			}
		}

		// Token: 0x0400228C RID: 8844
		public readonly string tabNameKey;

		// Token: 0x0400228D RID: 8845
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int tabPriority;
	}

	// Token: 0x02000564 RID: 1380
	public class ActionGroup : IComparable<PlayerActionData.ActionGroup>
	{
		// Token: 0x06002CBC RID: 11452 RVA: 0x0011C248 File Offset: 0x0011A448
		public ActionGroup(string _groupNameKey, string _groupDescKey, int _groupPriority, PlayerActionData.ActionTab _actionTab)
		{
			this.groupNameKey = _groupNameKey;
			this.groupDescKey = _groupDescKey ?? (this.groupNameKey.Replace("Name", "") + "Desc");
			this.groupPriority = _groupPriority;
			this.actionTab = _actionTab;
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x0011C29C File Offset: 0x0011A49C
		public int CompareTo(PlayerActionData.ActionGroup _other)
		{
			return this.groupPriority.CompareTo(_other.groupPriority);
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06002CBE RID: 11454 RVA: 0x0011C2BD File Offset: 0x0011A4BD
		public string LocalizedName
		{
			get
			{
				return Localization.Get(this.groupNameKey, false, null);
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06002CBF RID: 11455 RVA: 0x0011C2CC File Offset: 0x0011A4CC
		public string LocalizedDescription
		{
			get
			{
				string text = Localization.Get(this.groupDescKey, false, null);
				if (!(text != this.groupDescKey))
				{
					return null;
				}
				return text;
			}
		}

		// Token: 0x0400228E RID: 8846
		public readonly string groupNameKey;

		// Token: 0x0400228F RID: 8847
		public readonly string groupDescKey;

		// Token: 0x04002290 RID: 8848
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int groupPriority;

		// Token: 0x04002291 RID: 8849
		public readonly PlayerActionData.ActionTab actionTab;
	}

	// Token: 0x02000565 RID: 1381
	public class ActionUserData
	{
		// Token: 0x06002CC0 RID: 11456 RVA: 0x0011C2F8 File Offset: 0x0011A4F8
		public ActionUserData(string _actionNameKey, string _actionDescKey, PlayerActionData.ActionGroup _actionGroup, PlayerActionData.EAppliesToInputType _appliesToInputType = PlayerActionData.EAppliesToInputType.Both, bool _allowRebind = true, bool _allowMultipleRebindings = false, bool _doNotDisplay = false, bool _defaultOnStartup = true)
		{
			this.actionNameKey = _actionNameKey;
			this.actionDescKey = _actionDescKey ?? (this.actionNameKey.Replace("Name", "") + "Desc");
			this.actionGroup = _actionGroup;
			this.appliesToInputType = _appliesToInputType;
			this.allowRebind = _allowRebind;
			this.allowMultipleBindings = _allowMultipleRebindings;
			this.doNotDisplay = _doNotDisplay;
			this.defaultOnStartup = _defaultOnStartup;
			if (this.actionGroup == null)
			{
				throw new ArgumentNullException("_actionGroup");
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06002CC1 RID: 11457 RVA: 0x0011C37E File Offset: 0x0011A57E
		public string LocalizedName
		{
			get
			{
				return Localization.Get(this.actionNameKey, false, null);
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x0011C390 File Offset: 0x0011A590
		public string LocalizedDescription
		{
			get
			{
				string text = Localization.Get(this.actionDescKey, false, null);
				if (!(text != this.actionDescKey))
				{
					return null;
				}
				return text;
			}
		}

		// Token: 0x04002292 RID: 8850
		public readonly string actionNameKey;

		// Token: 0x04002293 RID: 8851
		public readonly string actionDescKey;

		// Token: 0x04002294 RID: 8852
		public readonly PlayerActionData.ActionGroup actionGroup;

		// Token: 0x04002295 RID: 8853
		public readonly PlayerActionData.EAppliesToInputType appliesToInputType;

		// Token: 0x04002296 RID: 8854
		public readonly bool allowRebind;

		// Token: 0x04002297 RID: 8855
		public readonly bool allowMultipleBindings;

		// Token: 0x04002298 RID: 8856
		public readonly bool doNotDisplay;

		// Token: 0x04002299 RID: 8857
		public readonly bool defaultOnStartup;
	}
}
