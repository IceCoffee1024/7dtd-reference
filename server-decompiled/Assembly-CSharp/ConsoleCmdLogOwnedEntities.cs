using System;
using System.Collections.Generic;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000242 RID: 578
[Preserve]
public class ConsoleCmdLogOwnedEntities : ConsoleCmdAbstract
{
	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x0600114D RID: 4429 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsExecuteOnClient
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001AA RID: 426
	// (get) Token: 0x0600114E RID: 4430 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypes
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x170001AB RID: 427
	// (get) Token: 0x0600114F RID: 4431 RVA: 0x00060627 File Offset: 0x0005E827
	public override DeviceFlag AllowedDeviceTypesClient
	{
		get
		{
			return DeviceFlag.StandaloneWindows | DeviceFlag.StandaloneLinux | DeviceFlag.StandaloneOSX | DeviceFlag.XBoxSeriesS | DeviceFlag.XBoxSeriesX | DeviceFlag.PS5;
		}
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0006DC84 File Offset: 0x0006BE84
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string[] getCommands()
	{
		return new string[] { "playerOwnedEntities", "poe" };
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0006DC9C File Offset: 0x0006BE9C
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getDescription()
	{
		return "Lists player owned entities.";
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0006DCA3 File Offset: 0x0006BEA3
	[PublicizedFrom(EAccessModifier.Protected)]
	public override string getHelp()
	{
		return this.buildHelpLog();
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0006DCAC File Offset: 0x0006BEAC
	[PublicizedFrom(EAccessModifier.Private)]
	public string buildHelpLog()
	{
		return "Player Owned Entities help:" + Environment.NewLine + "[Client Commands]" + Environment.NewLine + "poe - Lists owned entities for the local player" + Environment.NewLine + "[Server/Host Commands]" + Environment.NewLine + "poe - Lists owned entities for all players online" + Environment.NewLine + "[PlayerName] - Lists the owned entities for passed online player (ex. poe [PlayerName])" + Environment.NewLine;
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0006DD14 File Offset: 0x0006BF14
	public override void Execute(List<string> _params, CommandSenderInfo _senderInfo)
	{
		if (_params.Count == 0)
		{
			if (SingletonMonoBehaviour<ConnectionManager>.Instance.IsClient)
			{
				EntityPlayerLocal primaryPlayer = GameManager.Instance.World.GetPrimaryPlayer();
				if (primaryPlayer)
				{
					Log.Out("Client Player Owned Entities" + Environment.NewLine + this.logPlayerOwnedEntities(primaryPlayer.entityId));
					return;
				}
			}
			else
			{
				string text = "Game Player Owned Entities" + Environment.NewLine;
				Log.Out(this.logPlayerOwnedEntities(text));
			}
			return;
		}
		if (_params[0].ContainsCaseInsensitive("help"))
		{
			Log.Out(this.buildHelpLog());
			return;
		}
		if (_params.Count > 0)
		{
			List<EntityPlayer> list = GameManager.Instance.World.Players.list;
			for (int i = 0; i < list.Count; i++)
			{
				EntityPlayer entityPlayer = list[i];
				if (entityPlayer.EntityName.ContainsCaseInsensitive(_params[0]))
				{
					Log.Out(entityPlayer.EntityName + " Owned Entities" + Environment.NewLine + this.logPlayerOwnedEntities(entityPlayer.entityId));
					return;
				}
			}
			return;
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x0006DE2C File Offset: 0x0006C02C
	[PublicizedFrom(EAccessModifier.Private)]
	public string logPlayerOwnedEntities(string header)
	{
		string text = header + Environment.NewLine;
		foreach (KeyValuePair<PlatformUserIdentifierAbs, PersistentPlayerData> keyValuePair in GameManager.Instance.GetPersistentPlayerList().Players)
		{
			text += this.logPlayerOwnedEntities(keyValuePair.Value.EntityId);
		}
		return text;
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0006DEA4 File Offset: 0x0006C0A4
	[PublicizedFrom(EAccessModifier.Private)]
	public string logPlayerOwnedEntities(int entityId)
	{
		string text = string.Empty;
		EntityPlayer entityPlayer = GameManager.Instance.World.GetEntity(entityId) as EntityPlayer;
		if (entityPlayer)
		{
			List<OwnedEntityData> ownedEntities = entityPlayer.ownedEntities;
			string text2 = string.Empty;
			for (int i = 0; i < ownedEntities.Count; i++)
			{
				OwnedEntityData ownedEntityData = ownedEntities[i];
				text2 = text2 + string.Format("entityId: {0}, classId: {1}, lastKnownPosition: {2}", ownedEntityData.Id, EntityClass.GetEntityClassName(ownedEntityData.ClassId), ownedEntityData.hasLastKnownPosition ? ownedEntityData.LastKnownPosition.ToString() : "none") + Environment.NewLine;
			}
			text += string.Format("[{0} - ({1})]" + Environment.NewLine + "{2}", entityPlayer.EntityName, ownedEntities.Count, text2);
		}
		return text;
	}
}
