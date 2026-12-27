using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for 3DS → 3MF.</summary>
public sealed class ThreedsToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "3ds";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "3DS to 3MF";
}
