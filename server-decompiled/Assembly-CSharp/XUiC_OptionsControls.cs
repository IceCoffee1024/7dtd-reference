using System;
using System.Collections.Generic;
using InControl;
using UnityEngine.Scripting;

// Token: 0x02000DBF RID: 3519
[UnityEngine.Scripting.Preserve]
public class XUiC_OptionsControls : XUiC_OptionsControlsBase
{
	// Token: 0x17000BA9 RID: 2985
	// (get) Token: 0x06006AD2 RID: 27346 RVA: 0x002A14F4 File Offset: 0x0029F6F4
	[XuiXmlBinding("mouse_sensitivity_min")]
	public float MouseSensitivityMin
	{
		get
		{
			return 0.01f;
		}
	}

	// Token: 0x17000BAA RID: 2986
	// (get) Token: 0x06006AD3 RID: 27347 RVA: 0x000D7946 File Offset: 0x000D5B46
	[XuiXmlBinding("mouse_sensitivity_max")]
	public float MouseSensitivityMax
	{
		get
		{
			return 1.5f;
		}
	}

	// Token: 0x06006AD4 RID: 27348 RVA: 0x002A14FB File Offset: 0x0029F6FB
	public override void Init()
	{
		base.Init();
		XUiC_OptionsControls.ID = base.WindowGroup.Id;
	}

	// Token: 0x06006AD5 RID: 27349 RVA: 0x002A1514 File Offset: 0x0029F714
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createControlsEntries()
	{
		SortedDictionary<PlayerActionData.ActionTab, SortedDictionary<PlayerActionData.ActionGroup, List<PlayerAction>>> sortedDictionary = new SortedDictionary<PlayerActionData.ActionTab, SortedDictionary<PlayerActionData.ActionGroup, List<PlayerAction>>>();
		PlayerActionsBase[] array = new PlayerActionsBase[]
		{
			this.xui.playerUI.playerInput,
			this.xui.playerUI.playerInput.VehicleActions,
			this.xui.playerUI.playerInput.PermanentActions,
			this.xui.playerUI.playerInput.GUIActions,
			PlayerActionsGlobal.Instance
		};
		for (int i = 0; i < array.Length; i++)
		{
			foreach (PlayerAction playerAction in array[i].Actions)
			{
				PlayerActionData.ActionUserData actionUserData = playerAction.UserData as PlayerActionData.ActionUserData;
				if (actionUserData != null && !actionUserData.doNotDisplay)
				{
					PlayerActionData.EAppliesToInputType appliesToInputType = actionUserData.appliesToInputType;
					if (appliesToInputType != PlayerActionData.EAppliesToInputType.None && appliesToInputType != PlayerActionData.EAppliesToInputType.ControllerOnly)
					{
						SortedDictionary<PlayerActionData.ActionGroup, List<PlayerAction>> sortedDictionary2;
						if (!sortedDictionary.TryGetValue(actionUserData.actionGroup.actionTab, out sortedDictionary2))
						{
							sortedDictionary2 = new SortedDictionary<PlayerActionData.ActionGroup, List<PlayerAction>>();
							sortedDictionary.Add(actionUserData.actionGroup.actionTab, sortedDictionary2);
						}
						List<PlayerAction> list;
						if (!sortedDictionary2.TryGetValue(actionUserData.actionGroup, out list))
						{
							list = new List<PlayerAction>();
							sortedDictionary2.Add(actionUserData.actionGroup, list);
						}
						list.Add(playerAction);
					}
				}
			}
		}
		int num = 1;
		foreach (KeyValuePair<PlayerActionData.ActionTab, SortedDictionary<PlayerActionData.ActionGroup, List<PlayerAction>>> keyValuePair in sortedDictionary)
		{
			this.TabSelector.SetTabCaption(num, Localization.Get(keyValuePair.Key.tabNameKey, false, null));
			XUiC_OptionsControlsBase.XUiC_BindingEntry[] childControllers = this.TabSelector.GetTab(num).GetChildControllers<XUiC_OptionsControlsBase.XUiC_BindingEntry>("", null);
			int num2 = 0;
			int num3 = 0;
			foreach (KeyValuePair<PlayerActionData.ActionGroup, List<PlayerAction>> keyValuePair2 in keyValuePair.Value)
			{
				if (num2 > 0)
				{
					childControllers[num3].Action = null;
					num3++;
				}
				num2++;
				foreach (PlayerAction playerAction2 in keyValuePair2.Value)
				{
					childControllers[num3].Action = playerAction2;
					num3++;
				}
			}
			num++;
		}
		this.IsDirty = true;
	}

	// Token: 0x040051C6 RID: 20934
	public static string ID = "";
}
