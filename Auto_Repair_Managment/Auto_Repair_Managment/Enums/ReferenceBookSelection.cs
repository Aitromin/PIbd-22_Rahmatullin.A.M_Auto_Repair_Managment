using System.Diagnostics.Tracing;

namespace Auto_Repair_Managment.Enums;

[Flags]
public enum ReferenceBookSelection
{
    None = 0,
    Mechanics = 1,
    WorkTypes = 2,
    SpareParts = 4

}
