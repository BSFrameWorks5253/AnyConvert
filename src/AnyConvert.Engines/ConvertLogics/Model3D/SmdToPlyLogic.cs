using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Studiomdl data (SMD) → PLY.</summary>
public sealed class SmdToPlyLogic : ConversionPairLogicBase
{
    public override string From => "smd";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Studiomdl data (SMD) to PLY";
}
