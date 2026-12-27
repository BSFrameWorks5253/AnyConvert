using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → CUR.</summary>
public sealed class SgiToCurLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to CUR";
}
