using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for 3MF → STL.</summary>
public sealed class ThreemfToStlLogic : ConversionPairLogicBase
{
    public override string From => "3mf";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "3MF to STL";
}
