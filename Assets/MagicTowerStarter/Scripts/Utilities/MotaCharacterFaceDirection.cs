using UnityEngine;
using UnityGameStarter.CommonData;

public enum MotaDirection
{
    Down, Left, Right, Up
}

public static class MotaDirectionConverter
{
    public static MotaDirection ConvertToMota(this Direction2D direction) => direction switch
    {
        Direction2D.Down => MotaDirection.Down,
        Direction2D.Up => MotaDirection.Up,
        Direction2D.Left => MotaDirection.Left,
        Direction2D.DownLeft => MotaDirection.Left,
        Direction2D.UpLeft => MotaDirection.Left,
        Direction2D.Right => MotaDirection.Right,
        Direction2D.DownRight => MotaDirection.Right,
        Direction2D.UpRight => MotaDirection.Right,
        _ => MotaDirection.Down
    };

    public static Direction2D MotaToGeneral(this MotaDirection direction) => direction switch
    {
        MotaDirection.Down => Direction2D.Down,
        MotaDirection.Left => Direction2D.Left,
        MotaDirection.Right => Direction2D.Right,
        MotaDirection.Up => Direction2D.Up,
        _ => Direction2D.Down,
    };

    public static MotaDirection VectorToEnum(this Vector2 vector)
        => vector.VectorToEnum2D().ConvertToMota();

    public static Vector2 EnumToVector2(this MotaDirection direction)
        => direction.MotaToGeneral().EnumToVector2D();
}