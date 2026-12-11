using System;
using UnityEngine;

// Token: 0x02000645 RID: 1605
public class MapObjectWaypoint : MapObject
{
	// Token: 0x0600343F RID: 13375 RVA: 0x0014EFD0 File Offset: 0x0014D1D0
	public MapObjectWaypoint(Waypoint _w)
		: base(EnumMapObjectType.MapMarker, _w.pos.ToVector3(), (long)MapObjectWaypoint.MapObjectWaypointKeys, null, false)
	{
		this.waypoint = _w;
		_w.MapObjectKey = (long)MapObjectWaypoint.MapObjectWaypointKeys++;
		this.name = _w.name.Text;
		this.iconName = _w.icon;
	}

	// Token: 0x06003440 RID: 13376 RVA: 0x0014F02F File Offset: 0x0014D22F
	public override string GetMapIcon()
	{
		return this.iconName;
	}

	// Token: 0x06003441 RID: 13377 RVA: 0x0014F02F File Offset: 0x0014D22F
	public override string GetCompassIcon()
	{
		return this.iconName;
	}

	// Token: 0x06003442 RID: 13378 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsOnCompass()
	{
		return true;
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x0014F037 File Offset: 0x0014D237
	public override bool IsTracked()
	{
		return this.waypoint.bTracked;
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x0014F044 File Offset: 0x0014D244
	public override float GetMaxCompassDistance()
	{
		return (float)(this.waypoint.bTracked ? 1000 : 1000);
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x0014F060 File Offset: 0x0014D260
	public override float GetMinCompassDistance()
	{
		return (float)(this.waypoint.bTracked ? 250 : 0);
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x0014F078 File Offset: 0x0014D278
	public override float GetMaxCompassIconScale()
	{
		return base.GetMaxCompassIconScale();
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x0014F080 File Offset: 0x0014D280
	public override float GetMinCompassIconScale()
	{
		return base.GetMinCompassIconScale();
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override int GetLayerForMapIcon()
	{
		return 0;
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x0001FF61 File Offset: 0x0001E161
	public override bool IsMapIconEnabled()
	{
		return true;
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x0014E806 File Offset: 0x0014CA06
	public override void SetPosition(Vector3 _pos)
	{
		this.position = _pos;
	}

	// Token: 0x0600344B RID: 13387 RVA: 0x0014F088 File Offset: 0x0014D288
	public override string GetName()
	{
		return this.waypoint.name.Text;
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool IsShowName()
	{
		return false;
	}

	// Token: 0x0400292D RID: 10541
	[PublicizedFrom(EAccessModifier.Private)]
	public string name;

	// Token: 0x0400292E RID: 10542
	[PublicizedFrom(EAccessModifier.Private)]
	public string iconName;

	// Token: 0x0400292F RID: 10543
	public Waypoint waypoint;

	// Token: 0x04002930 RID: 10544
	[PublicizedFrom(EAccessModifier.Private)]
	public static int MapObjectWaypointKeys;
}
