using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF → OTF.</summary>
public sealed class WoffToOtfLogic : ConversionPairLogicBase
{
    public override string From => "woff";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF to OTF";
}
