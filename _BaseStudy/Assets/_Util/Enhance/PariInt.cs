public struct PairInt
{
	public int x, y;
	public PairInt(int _x, int _y) { x = _x; y = _y; }
	public PairInt(string str) { x = int.Parse(str.Split(',')[0]); y = int.Parse(str.Split(',')[1]); }
	public static bool operator ==(PairInt lhs, PairInt rhs) { return (lhs.x == rhs.x && lhs.y == rhs.y); }
	public static bool operator !=(PairInt lhs, PairInt rhs) { return (lhs.x != rhs.x || lhs.y != rhs.y); }
}