using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → PLY.</summary>
public sealed class ObjToPlyLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to PLY";
}
