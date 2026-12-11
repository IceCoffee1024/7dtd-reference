using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020013BC RID: 5052
public class AssetBundleManager
{
	// Token: 0x170012F7 RID: 4855
	// (get) Token: 0x06009EE9 RID: 40681 RVA: 0x003C280E File Offset: 0x003C0A0E
	public static AssetBundleManager Instance
	{
		get
		{
			AssetBundleManager assetBundleManager;
			if ((assetBundleManager = AssetBundleManager.instance) == null)
			{
				assetBundleManager = (AssetBundleManager.instance = new AssetBundleManager());
			}
			return assetBundleManager;
		}
	}

	// Token: 0x06009EEA RID: 40682 RVA: 0x003C2824 File Offset: 0x003C0A24
	[PublicizedFrom(EAccessModifier.Private)]
	public AssetBundleManager()
	{
	}

	// Token: 0x06009EEB RID: 40683 RVA: 0x003C2838 File Offset: 0x003C0A38
	public void LoadAssetBundle(string _name, bool _forceBundle = false)
	{
		string text;
		if (Path.IsPathRooted(_name))
		{
			text = _name;
		}
		else
		{
			text = string.Concat(new string[]
			{
				GameIO.GetApplicationPath(),
				"/Data/Bundles/Standalone",
				BundleTags.Tag,
				"/",
				_name
			});
		}
		string text2 = _name + 1.ToString();
		if (!this.dictAssetBundleRefs.ContainsKey(text2))
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Log.Error("Loading AssetBundle \"" + text + "\" failed: Parent folder not found!");
				return;
			}
			string fileName = Path.GetFileName(text);
			text = null;
			foreach (string text3 in Directory.EnumerateFiles(directoryName))
			{
				if (Path.GetFileName(text3).EqualsCaseInsensitive(fileName))
				{
					text = text3;
					break;
				}
			}
			if (text == null)
			{
				Log.Error("Loading AssetBundle \"" + fileName + "\" failed: File not found!");
				return;
			}
			AssetBundle assetBundle = AssetBundle.LoadFromFile(text);
			if (assetBundle == null)
			{
				Log.Error("Loading AssetBundle \"" + text + "\" failed!");
				return;
			}
			AssetBundleManager.AssetBundleRef assetBundleRef = new AssetBundleManager.AssetBundleRef(text, 1);
			assetBundleRef.assetBundle = assetBundle;
			this.dictAssetBundleRefs.Add(text2, assetBundleRef);
		}
	}

	// Token: 0x06009EEC RID: 40684 RVA: 0x003C2988 File Offset: 0x003C0B88
	public T Get<T>(string _bundleName, string _objName, bool _forceBundle = false) where T : global::UnityEngine.Object
	{
		return this._get<T>(_bundleName, _objName, _forceBundle, false);
	}

	// Token: 0x06009EED RID: 40685 RVA: 0x003C2994 File Offset: 0x003C0B94
	public T Get<T>(DataLoader.DataPathIdentifier _dpi, bool _useRelativePath, bool _forceBundle = false) where T : global::UnityEngine.Object
	{
		return this._get<T>(_dpi.BundlePath, _dpi.AssetName, _forceBundle, _useRelativePath);
	}

	// Token: 0x06009EEE RID: 40686 RVA: 0x003C29AC File Offset: 0x003C0BAC
	[PublicizedFrom(EAccessModifier.Private)]
	public T _get<T>(string _bundleName, string _objName, bool _forceBundle = false, bool _useRelativePath = false) where T : global::UnityEngine.Object
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return default(T);
		}
		if (!_useRelativePath)
		{
			if (_objName.IndexOf('/') > 0)
			{
				_objName = _objName.Substring(_objName.LastIndexOf('/') + 1);
			}
			_objName = GameIO.RemoveFileExtension(_objName);
		}
		return assetBundleRef.assetBundle.LoadAsset<T>(_objName);
	}

	// Token: 0x06009EEF RID: 40687 RVA: 0x003C2A18 File Offset: 0x003C0C18
	public AssetBundleManager.AssetBundleRequestTFP GetAsync<T>(string _bundleName, string _objName, bool _forceBundle = false) where T : global::UnityEngine.Object
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return null;
		}
		if (_objName.IndexOf('/') > 0)
		{
			_objName = _objName.Substring(_objName.LastIndexOf('/') + 1);
		}
		return new AssetBundleManager.AssetBundleRequestTFP(assetBundleRef.assetBundle.LoadAssetAsync<T>(GameIO.RemoveFileExtension(_objName)));
	}

	// Token: 0x06009EF0 RID: 40688 RVA: 0x003C2A7C File Offset: 0x003C0C7C
	public bool Contains(string _bundleName, string _objName, bool _forceBundle = false)
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return false;
		}
		if (_objName.IndexOf('/') > 0)
		{
			_objName = _objName.Substring(_objName.LastIndexOf('/') + 1);
		}
		return assetBundleRef.assetBundle.Contains(GameIO.RemoveFileExtension(_objName));
	}

	// Token: 0x06009EF1 RID: 40689 RVA: 0x003C2ADC File Offset: 0x003C0CDC
	public T[] GetAllObjects<T>(string _bundleName, string _subpath = null, bool _forceBundle = false) where T : global::UnityEngine.Object
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return null;
		}
		return assetBundleRef.assetBundle.LoadAllAssets<T>();
	}

	// Token: 0x06009EF2 RID: 40690 RVA: 0x003C2B18 File Offset: 0x003C0D18
	public AssetBundleManager.AssetBundleMassRequestTFP GetAllObjectsAsync<T>(string _bundleName, string _subpath = null, bool _forceBundle = false) where T : global::UnityEngine.Object
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return null;
		}
		return new AssetBundleManager.AssetBundleMassRequestTFP(assetBundleRef.assetBundle.LoadAllAssetsAsync<T>());
	}

	// Token: 0x06009EF3 RID: 40691 RVA: 0x003C2B58 File Offset: 0x003C0D58
	public string[] GetAllAssetNames(string _bundleName, bool _forceBundle = false)
	{
		string text = _bundleName + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (!this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			return null;
		}
		return assetBundleRef.assetBundle.GetAllAssetNames();
	}

	// Token: 0x06009EF4 RID: 40692 RVA: 0x003C2B94 File Offset: 0x003C0D94
	public void Unload(string _name, bool _forceBundle = false)
	{
		string text = _name + 1.ToString();
		AssetBundleManager.AssetBundleRef assetBundleRef;
		if (this.dictAssetBundleRefs.TryGetValue(text, out assetBundleRef))
		{
			assetBundleRef.assetBundle.Unload(true);
			assetBundleRef.assetBundle = null;
			this.dictAssetBundleRefs.Remove(text);
		}
	}

	// Token: 0x06009EF5 RID: 40693 RVA: 0x003C2BE4 File Offset: 0x003C0DE4
	public void UnloadAll(bool _forceBundle = false)
	{
		foreach (string text in this.dictAssetBundleRefs.Keys)
		{
			this.dictAssetBundleRefs[text].assetBundle.Unload(true);
			this.dictAssetBundleRefs[text].assetBundle = null;
		}
		this.dictAssetBundleRefs.Clear();
	}

	// Token: 0x0400789C RID: 30876
	[PublicizedFrom(EAccessModifier.Private)]
	public static AssetBundleManager instance;

	// Token: 0x0400789D RID: 30877
	[PublicizedFrom(EAccessModifier.Private)]
	public const int version = 1;

	// Token: 0x0400789E RID: 30878
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<string, AssetBundleManager.AssetBundleRef> dictAssetBundleRefs = new CaseInsensitiveStringDictionary<AssetBundleManager.AssetBundleRef>();

	// Token: 0x020013BD RID: 5053
	public class AssetBundleRequestTFP : CustomYieldInstruction
	{
		// Token: 0x170012F8 RID: 4856
		// (get) Token: 0x06009EF6 RID: 40694 RVA: 0x003C2C6C File Offset: 0x003C0E6C
		public global::UnityEngine.Object Asset
		{
			get
			{
				if (!this.IsBundleLoad)
				{
					return this.asset;
				}
				return this.request.asset;
			}
		}

		// Token: 0x170012F9 RID: 4857
		// (get) Token: 0x06009EF7 RID: 40695 RVA: 0x003C2C88 File Offset: 0x003C0E88
		public bool IsDone
		{
			get
			{
				return !this.IsBundleLoad || this.request.isDone;
			}
		}

		// Token: 0x170012FA RID: 4858
		// (get) Token: 0x06009EF8 RID: 40696 RVA: 0x003C2C9F File Offset: 0x003C0E9F
		public override bool keepWaiting
		{
			get
			{
				return this.IsBundleLoad && !this.request.isDone;
			}
		}

		// Token: 0x170012FB RID: 4859
		// (get) Token: 0x06009EF9 RID: 40697 RVA: 0x003C2CB9 File Offset: 0x003C0EB9
		public bool IsBundleLoad
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.request != null;
			}
		}

		// Token: 0x06009EFA RID: 40698 RVA: 0x003C2CC4 File Offset: 0x003C0EC4
		public AssetBundleRequestTFP(global::UnityEngine.Object _asset)
		{
			this.asset = _asset;
		}

		// Token: 0x06009EFB RID: 40699 RVA: 0x003C2CD3 File Offset: 0x003C0ED3
		public AssetBundleRequestTFP(AssetBundleRequest _request)
		{
			this.request = _request;
		}

		// Token: 0x0400789F RID: 30879
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly global::UnityEngine.Object asset;

		// Token: 0x040078A0 RID: 30880
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly AssetBundleRequest request;
	}

	// Token: 0x020013BE RID: 5054
	public class AssetBundleMassRequestTFP : CustomYieldInstruction
	{
		// Token: 0x170012FC RID: 4860
		// (get) Token: 0x06009EFC RID: 40700 RVA: 0x003C2CE2 File Offset: 0x003C0EE2
		public global::UnityEngine.Object[] Assets
		{
			get
			{
				if (!this.IsBundleLoad)
				{
					return this.assets;
				}
				return this.request.allAssets;
			}
		}

		// Token: 0x170012FD RID: 4861
		// (get) Token: 0x06009EFD RID: 40701 RVA: 0x003C2CFE File Offset: 0x003C0EFE
		public bool IsDone
		{
			get
			{
				return !this.IsBundleLoad || this.request.isDone;
			}
		}

		// Token: 0x170012FE RID: 4862
		// (get) Token: 0x06009EFE RID: 40702 RVA: 0x003C2D15 File Offset: 0x003C0F15
		public override bool keepWaiting
		{
			get
			{
				return this.IsBundleLoad && !this.request.isDone;
			}
		}

		// Token: 0x170012FF RID: 4863
		// (get) Token: 0x06009EFF RID: 40703 RVA: 0x003C2D2F File Offset: 0x003C0F2F
		public bool IsBundleLoad
		{
			[PublicizedFrom(EAccessModifier.Private)]
			get
			{
				return this.request != null;
			}
		}

		// Token: 0x06009F00 RID: 40704 RVA: 0x003C2D3A File Offset: 0x003C0F3A
		public AssetBundleMassRequestTFP(List<global::UnityEngine.Object> _assets)
		{
			this.assets = _assets.ToArray();
		}

		// Token: 0x06009F01 RID: 40705 RVA: 0x003C2D4E File Offset: 0x003C0F4E
		public AssetBundleMassRequestTFP(AssetBundleRequest _request)
		{
			this.request = _request;
		}

		// Token: 0x040078A1 RID: 30881
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly global::UnityEngine.Object[] assets;

		// Token: 0x040078A2 RID: 30882
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly AssetBundleRequest request;
	}

	// Token: 0x020013BF RID: 5055
	[PublicizedFrom(EAccessModifier.Private)]
	public class AssetBundleRef
	{
		// Token: 0x06009F02 RID: 40706 RVA: 0x003C2D5D File Offset: 0x003C0F5D
		public AssetBundleRef(string _url, int _version)
		{
			this.url = _url;
			this.version = _version;
		}

		// Token: 0x040078A3 RID: 30883
		public AssetBundle assetBundle;

		// Token: 0x040078A4 RID: 30884
		public int version;

		// Token: 0x040078A5 RID: 30885
		public string url;
	}
}
