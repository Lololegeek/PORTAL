namespace Portal.GMod.Entities.Model;

/// <summary>The <c>FL_</c> constants that PORTAL sets itself. Scripts can set any other.</summary>
[Flags]
internal enum EntityFlags
{
    None = 0,
    Client = 1 << 8,
    FakeClient = 1 << 9,
    KillMe = 1 << 27,
}
