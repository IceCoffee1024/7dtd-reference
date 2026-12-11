using System;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A4D RID: 6733
	[Preserve]
	public class ActionBlockDoorState : ActionBaseBlockAction
	{
		// Token: 0x0600CD10 RID: 52496 RVA: 0x004AD61E File Offset: 0x004AB81E
		[PublicizedFrom(EAccessModifier.Protected)]
		public override bool AllowInTrader()
		{
			return this.traderOnly;
		}

		// Token: 0x0600CD11 RID: 52497 RVA: 0x004AD628 File Offset: 0x004AB828
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BlockChangeInfo UpdateBlock(World world, Vector3i currentPos, BlockValue blockValue)
		{
			if (!blockValue.isair)
			{
				if (this.traderOnly && !world.IsWithinTraderArea(currentPos))
				{
					return null;
				}
				TileEntityComposite tileEntityComposite = world.GetTileEntity(currentPos) as TileEntityComposite;
				TEFeatureDoor tefeatureDoor;
				if (tileEntityComposite.TryGetSelfOrFeature<TEFeatureDoor>(out tefeatureDoor))
				{
					ActionBlockDoorState.OpenDoorStates openDoorStates = this.setOpen;
					bool flag = openDoorStates != ActionBlockDoorState.OpenDoorStates.Close && (openDoorStates != ActionBlockDoorState.OpenDoorStates.Toggle || !tefeatureDoor.IsOpen());
					tefeatureDoor.SetOpen(flag, this.animate);
					TEFeatureLockable tefeatureLockable;
					if (this.handleLock && tileEntityComposite.TryGetSelfOrFeature<TEFeatureLockable>(out tefeatureLockable))
					{
						tefeatureLockable.SetLocked(this.setLocked);
					}
					tefeatureDoor.HandleOpenCloseSound(currentPos);
					return new BlockChangeInfo(currentPos, blockValue);
				}
			}
			return null;
		}

		// Token: 0x0600CD12 RID: 52498 RVA: 0x004AD6D0 File Offset: 0x004AB8D0
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseEnum<ActionBlockDoorState.OpenDoorStates>(ActionBlockDoorState.PropSetOpenState, ref this.setOpen);
			properties.ParseBool(ActionBlockDoorState.PropTraderOnly, ref this.traderOnly);
			properties.ParseBool(ActionBlockDoorState.PropAnimate, ref this.animate);
			if (properties.Contains(ActionBlockDoorState.PropSetLockState))
			{
				this.handleLock = true;
				properties.ParseBool(ActionBlockDoorState.PropSetLockState, ref this.setLocked);
			}
		}

		// Token: 0x0600CD13 RID: 52499 RVA: 0x004AD73C File Offset: 0x004AB93C
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionBlockDoorState
			{
				setOpen = this.setOpen,
				setLocked = this.setLocked,
				handleLock = this.handleLock,
				traderOnly = this.traderOnly
			};
		}

		// Token: 0x04009B9D RID: 39837
		[PublicizedFrom(EAccessModifier.Protected)]
		public ActionBlockDoorState.OpenDoorStates setOpen;

		// Token: 0x04009B9E RID: 39838
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool setLocked;

		// Token: 0x04009B9F RID: 39839
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool traderOnly;

		// Token: 0x04009BA0 RID: 39840
		[PublicizedFrom(EAccessModifier.Protected)]
		public bool animate = true;

		// Token: 0x04009BA1 RID: 39841
		[PublicizedFrom(EAccessModifier.Private)]
		public bool handleLock;

		// Token: 0x04009BA2 RID: 39842
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropSetOpenState = "set_open";

		// Token: 0x04009BA3 RID: 39843
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropSetLockState = "set_lock";

		// Token: 0x04009BA4 RID: 39844
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropAnimate = "animate";

		// Token: 0x04009BA5 RID: 39845
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropTraderOnly = "trader_only";

		// Token: 0x02001A4E RID: 6734
		public enum OpenDoorStates
		{
			// Token: 0x04009BA7 RID: 39847
			Open,
			// Token: 0x04009BA8 RID: 39848
			Close,
			// Token: 0x04009BA9 RID: 39849
			Toggle
		}
	}
}
