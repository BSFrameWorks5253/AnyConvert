using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → 3MF.</summary>
public sealed class PlyToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to 3MF";
}
