using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for Studiomdl data (SMD) → STL.</summary>
public sealed class SmdToStlLogic : ConversionPairLogicBase
{
    public override string From => "smd";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "Studiomdl data (SMD) to STL";
}
