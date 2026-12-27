using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for PLY → Studiomdl data (SMD).</summary>
public sealed class PlyToSmdLogic : ConversionPairLogicBase
{
    public override string From => "ply";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "PLY to Studiomdl data (SMD)";
}
