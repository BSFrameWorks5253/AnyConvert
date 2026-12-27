using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for OTF → WOFF.</summary>
public sealed class OtfToWoffLogic : ConversionPairLogicBase
{
    public override string From => "otf";
    public override string To => "woff";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "OTF to WOFF";
}
