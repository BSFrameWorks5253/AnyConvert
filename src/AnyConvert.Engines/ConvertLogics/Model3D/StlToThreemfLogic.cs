using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → 3MF.</summary>
public sealed class StlToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to 3MF";
}
