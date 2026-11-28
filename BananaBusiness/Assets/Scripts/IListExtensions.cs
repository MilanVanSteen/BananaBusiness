using System.Collections.Generic;

public static class IListExtensions {
	public static void ShuffleDeck<T>(this IList<T> cards) {
		var count = cards.Count;
		var last = count - 1;
		for (var i = 0; i < last; ++i) {
			var r = UnityEngine.Random.Range(i, count);
			var tmp = cards[i];
			cards[i] = cards[r];
			cards[r] = tmp;
		}
	}
}