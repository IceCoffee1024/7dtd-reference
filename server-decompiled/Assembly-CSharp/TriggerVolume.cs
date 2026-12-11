using System;
using System.Collections.Generic;
using System.IO;
using PrefabVolumes;
using UnityEngine;

// Token: 0x020001CD RID: 461
public class TriggerVolume
{
	// Token: 0x06000E37 RID: 3639 RVA: 0x0005DABF File Offset: 0x0005BCBF
	public static TriggerVolume Create(PrefabTriggerVolume psv, Vector3i _boxMin, Vector3i _boxMax)
	{
		TriggerVolume triggerVolume = new TriggerVolume();
		triggerVolume.SetMinMax(_boxMin, _boxMax);
		triggerVolume.TriggersIndices = new List<byte>(psv.TriggersIndices);
		triggerVolume.AddToPrefabInstance();
		return triggerVolume;
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x0005DAE8 File Offset: 0x0005BCE8
	[PublicizedFrom(EAccessModifier.Private)]
	public void SetMinMax(Vector3i _boxMin, Vector3i _boxMax)
	{
		this.BoxMin = _boxMin;
		this.BoxMax = _boxMax;
		this.Center = ((this.BoxMin + this.BoxMax) * 0.5f).ToVector3();
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0005DB2C File Offset: 0x0005BD2C
	public PrefabInstance PrefabInstance
	{
		get
		{
			return this.prefabInstance;
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0005DB34 File Offset: 0x0005BD34
	public bool AddToPrefabInstance()
	{
		this.prefabInstance = GameManager.Instance.World.ChunkCache.ChunkProvider.GetDynamicPrefabDecorator().FindVolumeOwner(PrefabVolumeAbs.EVolumeType.Trigger, this.BoxMin, this.BoxMax);
		if (this.prefabInstance != null)
		{
			this.prefabInstance.AddTriggerVolume(this);
			return true;
		}
		return false;
	}

	// Token: 0x06000E3B RID: 3643 RVA: 0x0005DB89 File Offset: 0x0005BD89
	public void Reset()
	{
		this.isTriggered = false;
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0005DB92 File Offset: 0x0005BD92
	public bool HasAnyTriggers()
	{
		return this.TriggersIndices.Count > 0;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0005DBA4 File Offset: 0x0005BDA4
	public void CheckTouching(World _world, EntityPlayer _player)
	{
		if (this.isTriggered)
		{
			return;
		}
		Vector3 position = _player.position;
		position.y += 0.8f;
		if (position.x >= (float)this.BoxMin.x && position.x < (float)this.BoxMax.x && position.y >= (float)this.BoxMin.y && position.y < (float)this.BoxMax.y && position.z >= (float)this.BoxMin.z && position.z < (float)this.BoxMax.z)
		{
			this.Touch(_world, _player);
		}
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0005DC51 File Offset: 0x0005BE51
	public bool Intersects(Bounds bounds)
	{
		return BoundsUtils.Intersects(bounds, this.BoxMin, this.BoxMax);
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0005DC6F File Offset: 0x0005BE6F
	[PublicizedFrom(EAccessModifier.Private)]
	public void Touch(World _world, EntityPlayer _player)
	{
		this.isTriggered = true;
		_world.triggerManager.TriggerBlocks(_player, this.prefabInstance, this);
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0005DC8C File Offset: 0x0005BE8C
	public static TriggerVolume Read(BinaryReader _br)
	{
		TriggerVolume triggerVolume = new TriggerVolume();
		int num = (int)_br.ReadByte();
		triggerVolume.SetMinMax(new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()), new Vector3i(_br.ReadInt32(), _br.ReadInt32(), _br.ReadInt32()));
		int num2 = (int)_br.ReadByte();
		triggerVolume.TriggersIndices.Clear();
		for (int i = 0; i < num2; i++)
		{
			triggerVolume.TriggersIndices.Add(_br.ReadByte());
		}
		if (num > 1)
		{
			triggerVolume.isTriggered = _br.ReadBoolean();
		}
		return triggerVolume;
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0005DD1C File Offset: 0x0005BF1C
	public void Write(BinaryWriter _bw)
	{
		_bw.Write(2);
		_bw.Write(this.BoxMin.x);
		_bw.Write(this.BoxMin.y);
		_bw.Write(this.BoxMin.z);
		_bw.Write(this.BoxMax.x);
		_bw.Write(this.BoxMax.y);
		_bw.Write(this.BoxMax.z);
		_bw.Write((byte)this.TriggersIndices.Count);
		for (int i = 0; i < this.TriggersIndices.Count; i++)
		{
			_bw.Write(this.TriggersIndices[i]);
		}
		_bw.Write(this.isTriggered);
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0005DDDC File Offset: 0x0005BFDC
	[PublicizedFrom(EAccessModifier.Private)]
	public void DrawVolume()
	{
		Vector3 vector = this.BoxMin.ToVector3();
		vector -= Origin.position;
		Vector3 vector2 = this.BoxMax.ToVector3();
		vector2 -= Origin.position;
		Debug.DrawLine(vector, new Vector3(vector.x, vector.y, vector2.z), Color.blue, 1f);
		Debug.DrawLine(vector, new Vector3(vector2.x, vector.y, vector.z), Color.blue, 1f);
		Debug.DrawLine(new Vector3(vector.x, vector.y, vector2.z), new Vector3(vector2.x, vector.y, vector2.z), Color.blue, 1f);
		Debug.DrawLine(new Vector3(vector2.x, vector.y, vector.z), new Vector3(vector2.x, vector.y, vector2.z), Color.blue, 1f);
		Debug.DrawLine(new Vector3(vector.x, vector2.y, vector.z), new Vector3(vector.x, vector2.y, vector2.z), Color.cyan, 1f);
		Debug.DrawLine(new Vector3(vector.x, vector2.y, vector.z), new Vector3(vector2.x, vector2.y, vector.z), Color.cyan, 1f);
		Debug.DrawLine(new Vector3(vector.x, vector2.y, vector2.z), new Vector3(vector2.x, vector2.y, vector2.z), Color.cyan, 1f);
		Debug.DrawLine(new Vector3(vector2.x, vector2.y, vector.z), new Vector3(vector2.x, vector2.y, vector2.z), Color.cyan, 1f);
	}

	// Token: 0x06000E43 RID: 3651 RVA: 0x0005DFD8 File Offset: 0x0005C1D8
	public void DrawDebugLines(float _duration)
	{
		string text = string.Format("TriggerVolume{0},{1}", this.BoxMin, this.BoxMax);
		Color color = new Color(0.1f, 0.1f, 1f);
		if (this.isTriggered)
		{
			color = new Color(0f, 0f, 0.5f, 0.16f);
		}
		Vector3 vector = this.BoxMin.ToVector3();
		Vector3 vector2 = this.BoxMax.ToVector3();
		vector += DebugLines.InsideOffsetV * 2f;
		vector2 -= DebugLines.InsideOffsetV * 2f;
		DebugLines.Create(text, GameManager.Instance.World.GetPrimaryPlayer().RootTransform, color, color, 0.03f, 0.03f, _duration).AddCube(vector, vector2);
	}

	// Token: 0x04000C24 RID: 3108
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte VERSION = 2;

	// Token: 0x04000C25 RID: 3109
	[PublicizedFrom(EAccessModifier.Private)]
	public const float cPlayerYOffset = 0.8f;

	// Token: 0x04000C26 RID: 3110
	public static Vector3i chunkPadding = new Vector3i(12, 1, 12);

	// Token: 0x04000C27 RID: 3111
	[PublicizedFrom(EAccessModifier.Private)]
	public PrefabInstance prefabInstance;

	// Token: 0x04000C28 RID: 3112
	public List<byte> TriggersIndices = new List<byte>();

	// Token: 0x04000C29 RID: 3113
	public Vector3i BoxMin;

	// Token: 0x04000C2A RID: 3114
	public Vector3i BoxMax;

	// Token: 0x04000C2B RID: 3115
	public Vector3 Center;

	// Token: 0x04000C2C RID: 3116
	public bool isTriggered;
}
