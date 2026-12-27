using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → DPX.</summary>
public sealed class SgiToDpxLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to DPX";
}
