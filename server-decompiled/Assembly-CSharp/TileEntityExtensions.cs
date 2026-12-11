using System;

// Token: 0x02000C86 RID: 3206
public static class TileEntityExtensions
{
	// Token: 0x06006143 RID: 24899 RVA: 0x0026A73C File Offset: 0x0026893C
	public static T GetSelfOrFeature<T>(this ITileEntity _te) where T : class
	{
		T t;
		_te.TryGetSelfOrFeature<T>(out t);
		return t;
	}

	// Token: 0x06006144 RID: 24900 RVA: 0x0026A754 File Offset: 0x00268954
	public static bool TryGetSelfOrFeature<T>(this ITileEntity _te, out T _typedTe) where T : class
	{
		if (_te == null)
		{
			_typedTe = default(T);
			return false;
		}
		T t = _te as T;
		if (t != null)
		{
			_typedTe = t;
			return true;
		}
		TileEntityComposite tileEntityComposite = _te as TileEntityComposite;
		if (tileEntityComposite != null)
		{
			_typedTe = tileEntityComposite.GetFeature<T>();
			return _typedTe != null;
		}
		ITileEntityFeature tileEntityFeature = _te as ITileEntityFeature;
		if (tileEntityFeature != null)
		{
			_typedTe = tileEntityFeature.Parent.GetFeature<T>();
			return _typedTe != null;
		}
		_typedTe = default(T);
		return false;
	}
}
