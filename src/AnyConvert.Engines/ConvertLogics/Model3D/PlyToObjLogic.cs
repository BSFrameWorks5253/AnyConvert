using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → OBJ.</summary>
public sealed class PlyToObjLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "obj";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to OBJ";
}
