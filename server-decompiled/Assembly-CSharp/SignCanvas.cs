using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000A88 RID: 2696
public class SignCanvas : MonoBehaviour, ISignRenderingDataUpdateListener
{
	// Token: 0x170008DE RID: 2270
	// (get) Token: 0x06005119 RID: 20761 RVA: 0x001F1F07 File Offset: 0x001F0107
	// (set) Token: 0x0600511A RID: 20762 RVA: 0x001F1F0F File Offset: 0x001F010F
	public SignCanvas.CanvasState State
	{
		get
		{
			return this._state;
		}
		set
		{
			if (value == null)
			{
				return;
			}
			this._state = value;
			this._signDataAvailabilityDirty = true;
			this.UpdateRegistrations();
			this.RefreshRenderers();
		}
	}

	// Token: 0x170008DF RID: 2271
	// (get) Token: 0x0600511B RID: 20763 RVA: 0x001F1F2F File Offset: 0x001F012F
	public bool AllowedOnImposter
	{
		get
		{
			return this.allowedOnImposter;
		}
	}

	// Token: 0x170008E0 RID: 2272
	// (get) Token: 0x0600511C RID: 20764 RVA: 0x001F1F37 File Offset: 0x001F0137
	// (set) Token: 0x0600511D RID: 20765 RVA: 0x001F1F68 File Offset: 0x001F0168
	public float CanvasAspect
	{
		get
		{
			if (this.canvasDimensions.y == 0f)
			{
				return 1f;
			}
			return this.canvasDimensions.x / this.canvasDimensions.y;
		}
		set
		{
			this.canvasDimensions = new Vector2(value, 1f);
		}
	}

	// Token: 0x170008E1 RID: 2273
	// (get) Token: 0x0600511E RID: 20766 RVA: 0x001F1F7B File Offset: 0x001F017B
	public Texture BakedTexture
	{
		get
		{
			return this.bakedTexture;
		}
	}

	// Token: 0x170008E2 RID: 2274
	// (get) Token: 0x0600511F RID: 20767 RVA: 0x001F1F83 File Offset: 0x001F0183
	public float SizeSquared
	{
		get
		{
			return this._sizeSquared;
		}
	}

	// Token: 0x170008E3 RID: 2275
	// (get) Token: 0x06005120 RID: 20768 RVA: 0x001F1F8B File Offset: 0x001F018B
	// (set) Token: 0x06005121 RID: 20769 RVA: 0x001F1F98 File Offset: 0x001F0198
	public GlobalSignId SignId
	{
		get
		{
			return this.State.SignId;
		}
		set
		{
			if (this.State.SignId.Equals(value))
			{
				return;
			}
			this.State.SignId = value;
			this._signDataAvailabilityDirty = true;
			this.UpdateRegistrations();
			this.RefreshRenderers();
		}
	}

	// Token: 0x170008E4 RID: 2276
	// (get) Token: 0x06005122 RID: 20770 RVA: 0x001F1FD0 File Offset: 0x001F01D0
	public GlobalSignId DisplaySignId
	{
		get
		{
			if (this._signDataAvailabilityDirty)
			{
				SignData signData;
				this._signDataAvailable = SignDataManager.Instance.TryGetSignData(this.State.SignId, out signData);
				this._signDataDeleted = !this._signDataAvailable && SignDataManager.Instance.IsKnownDeleted(this.State.SignId);
				if (!this._signDataAvailable && !this._signDataDeleted)
				{
					Log.Error(string.Format("Failed to retrieve sign data for global id: '{0}'. World pos: {1}.", this.State.SignId.ToString(), this.GetWorldPosition()));
				}
				this._signDataAvailabilityDirty = false;
			}
			if (this._signDataAvailable)
			{
				return this.State.SignId;
			}
			if (!this._signDataDeleted)
			{
				return SignDataManager.ErrorSignId;
			}
			return SignData.defaultSignDataID;
		}
	}

	// Token: 0x170008E5 RID: 2277
	// (get) Token: 0x06005123 RID: 20771 RVA: 0x001F2099 File Offset: 0x001F0299
	// (set) Token: 0x06005124 RID: 20772 RVA: 0x001F20A6 File Offset: 0x001F02A6
	public SignCanvas.SignBlendMode BlendMode
	{
		get
		{
			return this.State.BlendMode;
		}
		set
		{
			if (this.State.BlendMode == value)
			{
				return;
			}
			this.State.BlendMode = value;
			this.RefreshRenderers();
		}
	}

	// Token: 0x170008E6 RID: 2278
	// (get) Token: 0x06005125 RID: 20773 RVA: 0x001F20C9 File Offset: 0x001F02C9
	// (set) Token: 0x06005126 RID: 20774 RVA: 0x001F20D6 File Offset: 0x001F02D6
	public bool ShowOnImposter
	{
		get
		{
			return this.State.ShowOnImposter;
		}
		set
		{
			this.State.ShowOnImposter = value;
		}
	}

	// Token: 0x170008E7 RID: 2279
	// (get) Token: 0x06005127 RID: 20775 RVA: 0x001F20E4 File Offset: 0x001F02E4
	// (set) Token: 0x06005128 RID: 20776 RVA: 0x001F20F1 File Offset: 0x001F02F1
	public CanvasRotationMode CanvasRotation
	{
		get
		{
			return this.State.CanvasRotation;
		}
		set
		{
			if (this.State.CanvasRotation == value)
			{
				return;
			}
			this.State.CanvasRotation = value;
			this.RefreshRenderers();
		}
	}

	// Token: 0x170008E8 RID: 2280
	// (get) Token: 0x06005129 RID: 20777 RVA: 0x001F2114 File Offset: 0x001F0314
	public float CanvasRotationRadians
	{
		get
		{
			return (float)this.CanvasRotation * 3.1415927f * 0.5f;
		}
	}

	// Token: 0x170008E9 RID: 2281
	// (get) Token: 0x0600512A RID: 20778 RVA: 0x001F212C File Offset: 0x001F032C
	public bool IsDecal
	{
		get
		{
			using (List<SignRenderer>.Enumerator enumerator = this.SignRenderers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsDecal)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	// Token: 0x0600512B RID: 20779 RVA: 0x001F2188 File Offset: 0x001F0388
	public void Initialize(SignDataManager.RenderingDataPatcher _alternativePatcher = null)
	{
		this._patchRenderingData = _alternativePatcher ?? new SignDataManager.RenderingDataPatcher(this.PatchRenderingData);
		base.GetComponentsInChildren<SignRenderer>(true, this.SignRenderers);
		this.CacheBoundsMetrics();
	}

	// Token: 0x0600512C RID: 20780 RVA: 0x001F21B4 File Offset: 0x001F03B4
	[PublicizedFrom(EAccessModifier.Private)]
	public void CacheBoundsMetrics()
	{
		if (this.SignRenderers.Count == 0)
		{
			this._localCenter = Vector3.zero;
			this._sizeSquared = 1f;
			return;
		}
		Bounds bounds = this.SignRenderers[0].Renderer.bounds;
		for (int i = 1; i < this.SignRenderers.Count; i++)
		{
			bounds.Encapsulate(this.SignRenderers[i].Renderer.bounds);
		}
		this._localCenter = base.transform.InverseTransformPoint(bounds.center);
		Vector3 size = bounds.size;
		float num = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
		this._sizeSquared = ((num > 0f) ? (num * num) : 1f);
	}

	// Token: 0x0600512D RID: 20781 RVA: 0x001F2284 File Offset: 0x001F0484
	public void SetTexture(Texture rt)
	{
		if (this.bakedTexture == rt)
		{
			return;
		}
		this.bakedTexture = rt;
		this.RefreshRenderers();
	}

	// Token: 0x0600512E RID: 20782 RVA: 0x001F22A2 File Offset: 0x001F04A2
	public Vector3 GetWorldPosition()
	{
		return base.transform.TransformPoint(this._localCenter) + Origin.position;
	}

	// Token: 0x0600512F RID: 20783 RVA: 0x001F22C0 File Offset: 0x001F04C0
	public void RefreshRenderers()
	{
		if (this == null || this.SignRenderers == null || this.SignRenderers.Count == 0)
		{
			return;
		}
		if (!SignDataManager.Instance.TryApplyRenderingData(this.DisplaySignId, this._patchRenderingData, this.SignRenderers, this.State.BlendMode, null))
		{
			Log.Error(string.Format("Failed to apply rendering data for sign with display id: '{0}'. World pos: {1}.", this.DisplaySignId.ToString(), this.GetWorldPosition()));
		}
	}

	// Token: 0x06005130 RID: 20784 RVA: 0x001F2344 File Offset: 0x001F0544
	public void PatchRenderingData(MaterialPropertyBlock mpb)
	{
		if (this.bakedTexture != null)
		{
			mpb.SetInteger(SignShaderIDs._UseTexture, 1);
			mpb.SetTexture(SignShaderIDs._BakedTexture, this.bakedTexture);
		}
		else
		{
			mpb.SetInteger(SignShaderIDs._UseTexture, 0);
			mpb.SetTexture(SignShaderIDs._BakedTexture, Texture2D.whiteTexture);
		}
		mpb.SetFloat(SignShaderIDs._CanvasRotation, this.CanvasRotationRadians);
	}

	// Token: 0x06005131 RID: 20785 RVA: 0x001F23AB File Offset: 0x001F05AB
	public void HandleRenderingDataUpdate()
	{
		this.RefreshRenderers();
	}

	// Token: 0x06005132 RID: 20786 RVA: 0x001F23B3 File Offset: 0x001F05B3
	public void HandleSignDataRemoved()
	{
		this._signDataAvailabilityDirty = true;
		this.SetTexture(null);
		this.UpdateRegistrations();
		this.RefreshRenderers();
	}

	// Token: 0x06005133 RID: 20787 RVA: 0x001F23CF File Offset: 0x001F05CF
	[PublicizedFrom(EAccessModifier.Private)]
	public void UpdateRegistrations()
	{
		SignTextureManager.Instance.Register(this);
		SignDataManager.Instance.RegisterListener(this.DisplaySignId, this, true);
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x001F23EE File Offset: 0x001F05EE
	public void Cleanup()
	{
		SignDataManager.Instance.DeregisterListener(this);
		SignTextureManager.Instance.Deregister(this);
		this.bakedTexture = null;
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x00067F74 File Offset: 0x00066174
	[Conditional("DEBUG_LOG_SIGN_CANVAS")]
	public static void DebugLog(string message)
	{
		Log.Out(message);
	}

	// Token: 0x04003E89 RID: 16009
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public SignCanvas.CanvasState _state = new SignCanvas.CanvasState();

	// Token: 0x04003E8A RID: 16010
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool allowedOnImposter = true;

	// Token: 0x04003E8B RID: 16011
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector2 canvasDimensions = Vector2.one;

	// Token: 0x04003E8C RID: 16012
	public List<SignRenderer> SignRenderers = new List<SignRenderer>();

	// Token: 0x04003E8D RID: 16013
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Texture bakedTexture;

	// Token: 0x04003E8E RID: 16014
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public SignDataManager.RenderingDataPatcher _patchRenderingData;

	// Token: 0x04003E8F RID: 16015
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool _signDataAvailabilityDirty = true;

	// Token: 0x04003E90 RID: 16016
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool _signDataAvailable = true;

	// Token: 0x04003E91 RID: 16017
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool _signDataDeleted;

	// Token: 0x04003E92 RID: 16018
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public Vector3 _localCenter = Vector3.zero;

	// Token: 0x04003E93 RID: 16019
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float _sizeSquared = 1f;

	// Token: 0x02000A89 RID: 2697
	public enum SignBlendMode
	{
		// Token: 0x04003E95 RID: 16021
		Cutout,
		// Token: 0x04003E96 RID: 16022
		AlphaBlend
	}

	// Token: 0x02000A8A RID: 2698
	public class CanvasState
	{
		// Token: 0x06005137 RID: 20791 RVA: 0x001F246F File Offset: 0x001F066F
		public SignCanvas.CanvasState Clone()
		{
			return new SignCanvas.CanvasState
			{
				SignId = this.SignId,
				BlendMode = this.BlendMode,
				ShowOnImposter = this.ShowOnImposter,
				CanvasRotation = this.CanvasRotation
			};
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x001F24A6 File Offset: 0x001F06A6
		public void Write(PooledBinaryWriter _bw)
		{
			this.SignId.ToStream(_bw);
			_bw.Write((byte)this.BlendMode);
			_bw.Write((byte)this.CanvasRotation);
			_bw.Write(this.ShowOnImposter);
		}

		// Token: 0x06005139 RID: 20793 RVA: 0x001F24D9 File Offset: 0x001F06D9
		public static SignCanvas.CanvasState Read(PooledBinaryReader _br)
		{
			return new SignCanvas.CanvasState
			{
				SignId = GlobalSignId.FromStream(_br),
				BlendMode = (SignCanvas.SignBlendMode)_br.ReadByte(),
				CanvasRotation = (CanvasRotationMode)_br.ReadByte(),
				ShowOnImposter = _br.ReadBoolean()
			};
		}

		// Token: 0x04003E97 RID: 16023
		public GlobalSignId SignId = SignData.defaultSignDataID;

		// Token: 0x04003E98 RID: 16024
		public SignCanvas.SignBlendMode BlendMode;

		// Token: 0x04003E99 RID: 16025
		public bool ShowOnImposter;

		// Token: 0x04003E9A RID: 16026
		public CanvasRotationMode CanvasRotation;
	}
}
