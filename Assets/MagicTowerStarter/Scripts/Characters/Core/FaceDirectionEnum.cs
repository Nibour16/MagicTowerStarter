using UnityEngine;

public enum FaceDirectionType 
{
    Down, Left, Right, Up
}

public static class FaceDirection 
{
    public static FaceDirectionType GetFaceDirectionType(Vector2 direction) 
    {
        if (direction == Vector2.down) return FaceDirectionType.Down;
        if (direction == Vector2.left) return FaceDirectionType.Left;
        if (direction == Vector2.right) return FaceDirectionType.Right;
        if (direction == Vector2.up) return FaceDirectionType.Up;

        return FaceDirectionType.Down;
    }

    public static Vector2 GetFaceDirectionByType(FaceDirectionType type) 
    {
        return type switch
        {
            FaceDirectionType.Down => Vector2.down,
            FaceDirectionType.Left => Vector2.left,
            FaceDirectionType.Right => Vector2.right,
            FaceDirectionType.Up => Vector2.up,
            _ => Vector2.down
        };
    }
}