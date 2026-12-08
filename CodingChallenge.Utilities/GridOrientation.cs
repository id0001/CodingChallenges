namespace CodingChallenge.Utilities;

public readonly record struct GridOrientation(Rotation Rotation, bool Flipped)
{
    public static GridOrientation None => new(Rotation.Degree0, false);

    public static GridOrientation[] All =>
    [
        new GridOrientation(Rotation.Degree0, false),
        new GridOrientation(Rotation.Degree90, false),
        new GridOrientation(Rotation.Degree180, false),
        new GridOrientation(Rotation.Degree270, false),
        new GridOrientation(Rotation.Degree0, true),
        new GridOrientation(Rotation.Degree90, true),
        new GridOrientation(Rotation.Degree180, true),
        new GridOrientation(Rotation.Degree270, true)
    ];

    public static GridOrientation[] Rotations =>
    [
        new GridOrientation(Rotation.Degree0, false),
        new GridOrientation(Rotation.Degree90, false),
        new GridOrientation(Rotation.Degree180, false),
        new GridOrientation(Rotation.Degree270, false)
    ];
}
