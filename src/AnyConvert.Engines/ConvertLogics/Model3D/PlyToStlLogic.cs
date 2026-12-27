using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → STL.</summary>
public sealed class PlyToStlLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to STL";
}
