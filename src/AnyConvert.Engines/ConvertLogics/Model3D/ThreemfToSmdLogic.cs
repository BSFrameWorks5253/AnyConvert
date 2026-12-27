using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for 3MF → Studiomdl data (SMD).</summary>
public sealed class ThreemfToSmdLogic : ConversionPairLogicBase
{
    public override string From => "3mf";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "3MF to Studiomdl data (SMD)";
}
