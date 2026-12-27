using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → DPX.</summary>
public sealed class IcoToDpxLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to DPX";
}
