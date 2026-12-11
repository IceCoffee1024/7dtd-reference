using System;
using UnityEngine;

// Token: 0x02000A83 RID: 2691
public class ImposterCanvas
{
	// Token: 0x170008DD RID: 2269
	// (get) Token: 0x06005100 RID: 20736 RVA: 0x001F1595 File Offset: 0x001EF795
	// (set) Token: 0x06005101 RID: 20737 RVA: 0x001F15B7 File Offset: 0x001EF7B7
	public SignCanvas.CanvasState State
	{
		get
		{
			if (!(this.Canvas != null))
			{
				return this.pendingCanvasState;
			}
			return this.Canvas.State;
		}
		set
		{
			if (this.Canvas != null)
			{
				this.Canvas.State = value;
				return;
			}
			this.pendingCanvasState = value;
		}
	}

	// Token: 0x06005102 RID: 20738 RVA: 0x001F15DC File Offset: 0x001EF7DC
	public ImposterCanvas Clone()
	{
		ImposterCanvas imposterCanvas = new ImposterCanvas();
		imposterCanvas.WorldPosition = this.WorldPosition;
		imposterCanvas.WorldRotation = this.WorldRotation;
		imposterCanvas.Size = this.Size;
		imposterCanvas.CanvasAspect = this.CanvasAspect;
		imposterCanvas.IsDecal = this.IsDecal;
		SignCanvas.CanvasState state = this.State;
		imposterCanvas.pendingCanvasState = ((state != null) ? state.Clone() : null);
		return imposterCanvas;
	}

	// Token: 0x06005103 RID: 20739 RVA: 0x001F1644 File Offset: 0x001EF844
	public void Write(PooledBinaryWriter _bw)
	{
		_bw.Write(2);
		_bw.Write(this.WorldPosition.x);
		_bw.Write(this.WorldPosition.y);
		_bw.Write(this.WorldPosition.z);
		_bw.Write(this.WorldRotation.x);
		_bw.Write(this.WorldRotation.y);
		_bw.Write(this.WorldRotation.z);
		_bw.Write(this.WorldRotation.w);
		_bw.Write(this.Size.x);
		_bw.Write(this.Size.y);
		_bw.Write(this.CanvasAspect);
		_bw.Write(this.IsDecal);
		this.State.Write(_bw);
	}

	// Token: 0x06005104 RID: 20740 RVA: 0x001F1718 File Offset: 0x001EF918
	public static ImposterCanvas Read(PooledBinaryReader _br)
	{
		ImposterCanvas imposterCanvas = new ImposterCanvas();
		ushort num = _br.ReadUInt16();
		imposterCanvas.WorldPosition.x = _br.ReadSingle();
		imposterCanvas.WorldPosition.y = _br.ReadSingle();
		imposterCanvas.WorldPosition.z = _br.ReadSingle();
		imposterCanvas.WorldRotation.x = _br.ReadSingle();
		imposterCanvas.WorldRotation.y = _br.ReadSingle();
		imposterCanvas.WorldRotation.z = _br.ReadSingle();
		imposterCanvas.WorldRotation.w = _br.ReadSingle();
		imposterCanvas.Size.x = _br.ReadSingle();
		imposterCanvas.Size.y = _br.ReadSingle();
		imposterCanvas.CanvasAspect = _br.ReadSingle();
		if (num >= 2)
		{
			imposterCanvas.IsDecal = _br.ReadBoolean();
		}
		imposterCanvas.pendingCanvasState = SignCanvas.CanvasState.Read(_br);
		return imposterCanvas;
	}

	// Token: 0x04003E72 RID: 15986
	[PublicizedFrom(EAccessModifier.Private)]
	public const ushort Version = 2;

	// Token: 0x04003E73 RID: 15987
	public Vector3 WorldPosition;

	// Token: 0x04003E74 RID: 15988
	public Quaternion WorldRotation;

	// Token: 0x04003E75 RID: 15989
	public Vector2 Size;

	// Token: 0x04003E76 RID: 15990
	public float CanvasAspect;

	// Token: 0x04003E77 RID: 15991
	public bool IsDecal;

	// Token: 0x04003E78 RID: 15992
	public SignCanvas Canvas;

	// Token: 0x04003E79 RID: 15993
	[PublicizedFrom(EAccessModifier.Private)]
	public SignCanvas.CanvasState pendingCanvasState = new SignCanvas.CanvasState();
}
