using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for FON → WOFF.</summary>
public sealed class FonToWoffLogic : ConversionPairLogicBase
{
    public override string From => "fon";
    public override string To => "woff";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "FON to WOFF";
}
