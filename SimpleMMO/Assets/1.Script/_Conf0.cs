
using System.Collections.Generic;
using UnityEngine;

public static class _Conf0
{
    public static float SpeedPlayer { get; private set; } = 2f;
    public static float SpeedMons { get; private set; } = 1f;

    public static int CountMons  { get; private set; } = 5;
    public static Vector3 PosMonsBorn { get; private set; } = new Vector3(0, 0, 15);

    public static List<Vector3> listRound12Pos { get; private set; }
    private static float radius = 1.7f;

    static _Conf0()
    {
        listRound12Pos = new List<Vector3>();

        for (int i = 0; i < 12; i++)
        {
            float angleHoriz = i * Mathf.PI * 2 / 12; // 水平角度，每30度一个点（实际上应为每360/12度）
            float x = radius * Mathf.Cos(angleHoriz);
            float z = radius * Mathf.Sin(angleHoriz);
            // 对于纬度，我们可以简单地使用半球面上的点，例如顶部和底部各一点，中间等分6次。
            // 这里我们简化处理为顶部和底部两点，中间四点均匀分布。
            float y = (i < 6) ? -radius : radius; // 或者使用Mathf.Sin(angleVert)来更平滑地分布。
            listRound12Pos.Add(new Vector3(x, 0f, z));
        }
    }
}
