using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → Studiomdl data (SMD).</summary>
public sealed class StlToSmdLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to Studiomdl data (SMD)";
}
