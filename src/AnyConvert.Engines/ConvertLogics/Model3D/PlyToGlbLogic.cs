using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → GLB.</summary>
public sealed class PlyToGlbLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to GLB";
}
