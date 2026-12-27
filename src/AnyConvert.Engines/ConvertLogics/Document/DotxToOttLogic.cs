using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → OTT.</summary>
public sealed class DotxToOttLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to OTT";
}
