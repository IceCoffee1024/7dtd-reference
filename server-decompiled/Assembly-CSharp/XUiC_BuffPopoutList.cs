using System;
using System.Collections.Generic;
using Audio;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000EE8 RID: 3816
[Preserve]
public class XUiC_BuffPopoutList : XUiController, IEntityUINotificationChanged
{
	// Token: 0x17000E1C RID: 3612
	// (get) Token: 0x060076E4 RID: 30436 RVA: 0x002CDF4D File Offset: 0x002CC14D
	// (set) Token: 0x060076E5 RID: 30437 RVA: 0x002CDF55 File Offset: 0x002CC155
	public EntityPlayer LocalPlayer
	{
		get; [PublicizedFrom(EAccessModifier.Internal)]
		set;
	}

	// Token: 0x060076E6 RID: 30438 RVA: 0x002CDF60 File Offset: 0x002CC160
	public override void Init()
	{
		base.Init();
		XUiController childById = base.GetChildById("item");
		XUiV_Sprite xuiV_Sprite = childById.GetChildById("BarContent").ViewComponent as XUiV_Sprite;
		this.barSpriteSize = new Vector2((float)xuiV_Sprite.Size.x, (float)xuiV_Sprite.Size.y);
		this.PrefabItems = childById.ViewComponent.UiTransform;
		this.height = (float)(childById.ViewComponent.Size.y + 2);
		this.xui.BuffPopoutList = this;
	}

	// Token: 0x060076E7 RID: 30439 RVA: 0x002CDFEE File Offset: 0x002CC1EE
	public override void Cleanup()
	{
		base.Cleanup();
		this.xui.BuffPopoutList = null;
	}

	// Token: 0x060076E8 RID: 30440 RVA: 0x002CE004 File Offset: 0x002CC204
	public override void Update(float _dt)
	{
		base.Update(_dt);
		if (this.LocalPlayer == null && XUi.IsGameRunning())
		{
			this.LocalPlayer = this.xui.playerUI.entityPlayer;
		}
		GUIWindowManager windowManager = this.xui.playerUI.windowManager;
		if (windowManager.IsHUDEnabled() || (this.xui.DragAndDropWindow.InMenu && windowManager.IsHUDPartialHidden()))
		{
			if (base.ViewComponent.IsVisible && this.LocalPlayer.IsDead())
			{
				base.ViewComponent.IsVisible = false;
			}
			else if (!base.ViewComponent.IsVisible && !this.LocalPlayer.IsDead())
			{
				base.ViewComponent.IsVisible = true;
			}
		}
		else
		{
			base.ViewComponent.IsVisible = false;
		}
		for (int i = 0; i < this.items.Count; i++)
		{
			XUiC_BuffPopoutList.Data data = this.items[i];
			if (data.Notification.Buff != null && data.Notification.Buff.Paused)
			{
				this.removeEntry(data.Notification, i);
				this.disabledItems.Add(data.Notification);
			}
			else
			{
				if (data.Notification.DisplayMode == EnumEntityUINotificationDisplayMode.IconPlusCurrentValue)
				{
					UILabel component = data.Item.transform.Find("TextContent").GetComponent<UILabel>();
					string units = data.Notification.Units;
					if (!(units == "%"))
					{
						if (!(units == "°"))
						{
							if (!(units == "cvar"))
							{
								if (!(units == "duration"))
								{
									if (data.Notification.Buff.BuffClass.DisplayValueKey != null)
									{
										if (data.Notification.Buff.BuffClass.DisplayValueFormat == BuffClass.CVarDisplayFormat.Time)
										{
											component.text = string.Format(Localization.Get(data.Notification.Buff.BuffClass.DisplayValueKey, false, null), XUiC_BuffPopoutList.GetCVarValueAsTimeString(data.Notification.CurrentValue));
										}
										else
										{
											component.text = string.Format(Localization.Get(data.Notification.Buff.BuffClass.DisplayValueKey, false, null), data.Notification.CurrentValue);
										}
									}
									else
									{
										component.text = ((int)data.Notification.CurrentValue).ToString();
									}
								}
								else
								{
									component.text = XUiC_BuffPopoutList.GetCVarValueAsTimeString(data.Notification.Buff.BuffClass.DurationMax - data.Notification.Buff.DurationInSeconds);
								}
							}
							else
							{
								BuffClass buffClass = data.Notification.Buff.BuffClass;
								if (buffClass.DisplayValueKey != null)
								{
									string text = Localization.Get(buffClass.DisplayValueKey, false, null);
									BuffClass.CVarDisplayFormat displayValueFormat = buffClass.DisplayValueFormat;
									if (displayValueFormat != BuffClass.CVarDisplayFormat.Time)
									{
										if (displayValueFormat == BuffClass.CVarDisplayFormat.Degrees)
										{
											component.text = string.Format(text, ValueDisplayFormatters.Temperature(data.Notification.CurrentValue, -1));
										}
										else
										{
											component.text = string.Format(text, data.Notification.CurrentValue);
										}
									}
									else
									{
										component.text = string.Format(text, XUiC_BuffPopoutList.GetCVarValueAsTimeString(data.Notification.CurrentValue));
									}
								}
								else if (buffClass.DisplayValueFormat == BuffClass.CVarDisplayFormat.Time)
								{
									component.text = XUiC_BuffPopoutList.GetCVarValueAsTimeString(data.Notification.CurrentValue);
								}
								else
								{
									component.text = ((int)data.Notification.CurrentValue).ToString();
								}
							}
						}
						else if (component != null)
						{
							component.text = ValueDisplayFormatters.Temperature(data.Notification.CurrentValue, -1);
						}
					}
					else if (component != null)
					{
						component.text = ((int)(data.Notification.CurrentValue * 100f)).ToString() + "%";
					}
				}
				else
				{
					EnumEntityUINotificationDisplayMode displayMode = data.Notification.DisplayMode;
				}
				bool flag = false;
				if (data.Notification.Buff != null)
				{
					flag = EffectManager.GetValue(PassiveEffects.BuffBlink, null, 0f, this.LocalPlayer, null, data.Notification.Buff.BuffClass.NameTag, false, false, false, true, true, 1, true, false) >= 1f;
				}
				if (data.Notification.Buff != null && (data.Notification.Buff.BuffClass.IconBlink || flag))
				{
					Color color = data.Notification.GetColor();
					float num = Mathf.PingPong(Time.time, 0.5f);
					data.Sprite.color = Color.Lerp(Color.grey, color, num * 4f);
					float num2 = 1f;
					if (num > 0.25f)
					{
						num2 = 1f + num - 0.25f;
					}
					data.Sprite.SetDimensions((int)(this.spriteSize.x * num2), (int)(this.spriteSize.y * num2));
				}
				else
				{
					data.Sprite.color = data.Notification.GetColor();
					data.Sprite.SetDimensions((int)this.spriteSize.x, (int)this.spriteSize.y);
				}
			}
		}
		if (this.disabledItems.Count > 0)
		{
			for (int j = this.disabledItems.Count - 1; j >= 0; j--)
			{
				EntityUINotification entityUINotification = this.disabledItems[j];
				if (!entityUINotification.Buff.Paused)
				{
					this.AddNotification(entityUINotification);
					this.disabledItems.RemoveAt(j);
				}
			}
			this.updateEntries();
		}
	}

	// Token: 0x060076E9 RID: 30441 RVA: 0x002CE5B7 File Offset: 0x002CC7B7
	public static string GetCVarValueAsTimeString(float cvarValue)
	{
		return XUiM_PlayerBuffs.GetCVarValueAsTimeString(cvarValue);
	}

	// Token: 0x060076EA RID: 30442 RVA: 0x002CE5C0 File Offset: 0x002CC7C0
	public override void OnOpen()
	{
		base.OnOpen();
		if (!this.initialized)
		{
			this.PrefabItems.gameObject.SetActive(false);
			EntityPlayer entityPlayer = this.xui.playerUI.entityPlayer;
			List<EntityUINotification> notifications = entityPlayer.PlayerStats.Notifications;
			for (int i = 0; i < notifications.Count; i++)
			{
				this.AddNotification(notifications[i]);
			}
			entityPlayer.PlayerStats.AddUINotificationChangedDelegate(this);
			this.initialized = true;
		}
	}

	// Token: 0x060076EB RID: 30443 RVA: 0x002CE63C File Offset: 0x002CC83C
	public override void OnClose()
	{
		base.OnClose();
		EntityPlayer entityPlayer = this.xui.playerUI.entityPlayer;
		if (entityPlayer != null)
		{
			entityPlayer.PlayerStats.RemoveUINotificationChangedDelegate(this);
		}
		this.initialized = false;
		for (int i = 0; i < this.items.Count; i++)
		{
			global::UnityEngine.Object.Destroy(this.items[i].Item.gameObject);
		}
		this.items.Clear();
	}

	// Token: 0x060076EC RID: 30444 RVA: 0x002CE6B8 File Offset: 0x002CC8B8
	[PublicizedFrom(EAccessModifier.Private)]
	public void removeEntry(EntityUINotification notification, int currentIndex = -1)
	{
		int num = ((currentIndex == -1) ? this.GetNotificationIndex(notification) : currentIndex);
		if (num == -1)
		{
			return;
		}
		TemporaryObject temporaryObject = this.items[num].Item.transform.GetComponent<TemporaryObject>();
		if (temporaryObject == null)
		{
			temporaryObject = this.items[num].Item.transform.gameObject.AddComponent<TemporaryObject>();
		}
		temporaryObject.enabled = true;
		TweenColor tweenColor = this.items[num].Item.transform.GetComponent<TweenColor>();
		if (tweenColor == null)
		{
			tweenColor = this.items[num].Item.transform.gameObject.AddComponent<TweenColor>();
		}
		tweenColor.from = Color.white;
		tweenColor.to = new Color(1f, 1f, 1f, 0f);
		tweenColor.enabled = true;
		tweenColor.duration = 0.4f;
		TweenScale tweenScale = this.items[num].Item.gameObject.AddComponent<TweenScale>();
		tweenScale.from = Vector3.one;
		tweenScale.to = Vector3.zero;
		tweenScale.enabled = true;
		tweenScale.duration = 0.5f;
		this.items.RemoveAt(num);
		this.updateEntries();
	}

	// Token: 0x060076ED RID: 30445 RVA: 0x002CE7FC File Offset: 0x002CC9FC
	[PublicizedFrom(EAccessModifier.Private)]
	public int GetNotificationIndex(EntityUINotification notification)
	{
		for (int i = 0; i < this.items.Count; i++)
		{
			if (this.items[i].Notification.Subject == notification.Subject)
			{
				if (notification.Subject != EnumEntityUINotificationSubject.Buff)
				{
					return i;
				}
				if (this.items[i].Notification.Buff.BuffClass.ShowOnHUD && this.items[i].Notification.Buff.BuffClass.Name == notification.Buff.BuffClass.Name)
				{
					return i;
				}
			}
		}
		return -1;
	}

	// Token: 0x060076EE RID: 30446 RVA: 0x002CE8AC File Offset: 0x002CCAAC
	[PublicizedFrom(EAccessModifier.Private)]
	public void updateEntries()
	{
		int num = 0;
		for (int i = 0; i < this.items.Count; i++)
		{
			if (!this.items[i].Notification.Buff.Paused)
			{
				TweenPosition tweenPosition = this.items[i].Item.GetComponent<TweenPosition>();
				if (tweenPosition)
				{
					global::UnityEngine.Object.Destroy(tweenPosition);
				}
				tweenPosition = this.items[i].Item.AddComponent<TweenPosition>();
				tweenPosition.from = this.items[i].Item.transform.localPosition;
				tweenPosition.to = new Vector3(this.items[i].Item.transform.localPosition.x, (float)num * this.height + (float)this.yOffset, this.items[i].Item.transform.localPosition.z);
				tweenPosition.enabled = true;
				num++;
			}
		}
	}

	// Token: 0x060076EF RID: 30447 RVA: 0x002CE9BB File Offset: 0x002CCBBB
	public void EntityUINotificationAdded(EntityUINotification _notification)
	{
		this.AddNotification(_notification);
	}

	// Token: 0x060076F0 RID: 30448 RVA: 0x002CE9C4 File Offset: 0x002CCBC4
	[PublicizedFrom(EAccessModifier.Private)]
	public void AddNotification(EntityUINotification _notification)
	{
		int notificationIndex = this.GetNotificationIndex(_notification);
		if (notificationIndex == -1)
		{
			if (_notification.Icon != "")
			{
				if (_notification.Buff != null)
				{
					if (!_notification.Buff.BuffClass.ShowOnHUD)
					{
						return;
					}
					if (_notification.Buff.Paused)
					{
						this.disabledItems.Add(_notification);
					}
				}
				GameObject gameObject = base.ViewComponent.UiTransform.gameObject.AddChild(this.PrefabItems.gameObject);
				gameObject.SetActive(true);
				gameObject.GetComponent<BoxCollider>().center = Vector3.zero;
				gameObject.GetComponent<UIPanel>();
				UIEventListener uieventListener = UIEventListener.Get(gameObject.gameObject);
				uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnNotificationClicked));
				gameObject.transform.Find("Background").GetComponent<UISprite>().color = Color.white;
				UISprite component = gameObject.transform.Find("Icon").GetComponent<UISprite>();
				component.atlas = this.xui.GetAtlasByName(((global::UnityEngine.Object)component.atlas).name, _notification.Icon);
				component.spriteName = _notification.Icon;
				component.color = _notification.GetColor();
				if (this.spriteSize == Vector2.zero)
				{
					this.spriteSize = new Vector2((float)component.width, (float)component.height);
				}
				UISprite component2 = gameObject.transform.Find("BarContent").GetComponent<UISprite>();
				UILabel component3 = gameObject.transform.Find("TextContent").GetComponent<UILabel>();
				if (_notification.DisplayMode == EnumEntityUINotificationDisplayMode.IconPlusCurrentValue)
				{
					string units = _notification.Units;
					if (!(units == "%"))
					{
						if (!(units == "°"))
						{
							if (component3 != null)
							{
								component3.text = _notification.CurrentValue.ToCultureInvariantString("0");
							}
						}
						else if (component3 != null)
						{
							component3.text = _notification.CurrentValue.ToCultureInvariantString("0") + "°";
						}
					}
					else if (component3 != null)
					{
						component3.text = (_notification.CurrentValue * 100f).ToCultureInvariantString("0") + "%";
					}
				}
				gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, (float)this.items.Count * this.height + (float)this.yOffset, gameObject.transform.localPosition.z);
				XUiC_BuffPopoutList.Data data = new XUiC_BuffPopoutList.Data();
				data.Item = gameObject;
				data.TimeAdded = Time.time;
				data.Notification = _notification;
				data.Sprite = component;
				data.BarSprite = component2;
				if (_notification.Buff != null && _notification.Buff.BuffClass.TooltipKey != null)
				{
					GameManager.ShowTooltip(this.xui.playerUI.entityPlayer, _notification.Buff.BuffClass.TooltipKey, false, false, 0f);
				}
				this.items.Add(data);
				return;
			}
		}
		else
		{
			this.items[notificationIndex].Notification = _notification;
			this.items[notificationIndex].TimeAdded = Time.time;
		}
	}

	// Token: 0x060076F1 RID: 30449 RVA: 0x002CED0D File Offset: 0x002CCF0D
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnNotificationClicked(GameObject go)
	{
		this.HandleClickForItem(go);
	}

	// Token: 0x060076F2 RID: 30450 RVA: 0x002CED18 File Offset: 0x002CCF18
	[PublicizedFrom(EAccessModifier.Private)]
	public void HandleClickForItem(GameObject go)
	{
		for (int i = 0; i < this.items.Count; i++)
		{
			if (this.items[i].Item == go)
			{
				Manager.PlayInsidePlayerHead("craft_click_craft", -1, 0f, false, false);
				if (!this.xui.playerUI.windowManager.IsWindowOpen("character"))
				{
					XUiC_WindowSelector.OpenSelectorAndWindow(this.xui.playerUI.entityPlayer, "character");
				}
				this.SelectedNotification = this.items[i].Notification;
				return;
			}
		}
	}

	// Token: 0x060076F3 RID: 30451 RVA: 0x002CEDB7 File Offset: 0x002CCFB7
	public void EntityUINotificationRemoved(EntityUINotification _notification)
	{
		this.removeEntry(_notification, -1);
	}

	// Token: 0x060076F4 RID: 30452 RVA: 0x002CEDC1 File Offset: 0x002CCFC1
	public void SetYOffset(int _yOffset)
	{
		if (_yOffset != this.yOffset)
		{
			this.yOffset = _yOffset;
			this.updateEntries();
		}
	}

	// Token: 0x060076F5 RID: 30453 RVA: 0x002CEDDC File Offset: 0x002CCFDC
	public void SetBuffBarLengthAndColor(string _buffName, float _length, Color _color)
	{
		XUiC_BuffPopoutList.Data data = null;
		foreach (XUiC_BuffPopoutList.Data data2 in this.items)
		{
			if (string.Compare(data2.Notification.Buff.BuffName, _buffName, true) == 0)
			{
				data = data2;
				break;
			}
		}
		if (data != null)
		{
			data.BarSprite.fillAmount = _length;
			data.BarSprite.color = _color;
			float num = this.barSpriteSize.x * _length;
			data.BarSprite.SetDimensions((int)num, (int)this.barSpriteSize.y);
		}
	}

	// Token: 0x0400581E RID: 22558
	[PublicizedFrom(EAccessModifier.Private)]
	public bool initialized;

	// Token: 0x0400581F RID: 22559
	[PublicizedFrom(EAccessModifier.Private)]
	public float height;

	// Token: 0x04005820 RID: 22560
	[PublicizedFrom(EAccessModifier.Private)]
	public int yOffset;

	// Token: 0x04005821 RID: 22561
	public Transform PrefabItems;

	// Token: 0x04005823 RID: 22563
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 spriteSize;

	// Token: 0x04005824 RID: 22564
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 barSpriteSize;

	// Token: 0x04005825 RID: 22565
	public EntityUINotification SelectedNotification;

	// Token: 0x04005826 RID: 22566
	[PublicizedFrom(EAccessModifier.Private)]
	public List<XUiC_BuffPopoutList.Data> items = new List<XUiC_BuffPopoutList.Data>();

	// Token: 0x04005827 RID: 22567
	[PublicizedFrom(EAccessModifier.Private)]
	public List<EntityUINotification> disabledItems = new List<EntityUINotification>();

	// Token: 0x02000EE9 RID: 3817
	[PublicizedFrom(EAccessModifier.Private)]
	public class Data
	{
		// Token: 0x04005828 RID: 22568
		public GameObject Item;

		// Token: 0x04005829 RID: 22569
		public float TimeAdded;

		// Token: 0x0400582A RID: 22570
		public EntityUINotification Notification;

		// Token: 0x0400582B RID: 22571
		public UISprite Sprite;

		// Token: 0x0400582C RID: 22572
		public UISprite BarSprite;
	}
}
