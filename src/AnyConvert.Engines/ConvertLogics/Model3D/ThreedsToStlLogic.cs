using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for 3DS → STL.</summary>
public sealed class ThreedsToStlLogic : ConversionPairLogicBase
{
    public override string From => "3ds";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "3DS to STL";
}
