using System;

// Token: 0x0200148F RID: 5263
public class DictionaryChangedEventArgs<TKey, TValue> : EventArgs
{
	// Token: 0x17001384 RID: 4996
	// (get) Token: 0x0600A49D RID: 42141 RVA: 0x003DA653 File Offset: 0x003D8853
	public TKey Key { get; }

	// Token: 0x17001385 RID: 4997
	// (get) Token: 0x0600A49E RID: 42142 RVA: 0x003DA65B File Offset: 0x003D885B
	public TValue Value { get; }

	// Token: 0x17001386 RID: 4998
	// (get) Token: 0x0600A49F RID: 42143 RVA: 0x003DA663 File Offset: 0x003D8863
	public ObservableDictionary<TKey, TValue>.EChangeType Action { get; }

	// Token: 0x0600A4A0 RID: 42144 RVA: 0x003DA66B File Offset: 0x003D886B
	public DictionaryChangedEventArgs(TKey key, TValue value, ObservableDictionary<TKey, TValue>.EChangeType action)
	{
		this.Key = key;
		this.Value = value;
		this.Action = action;
	}
}
