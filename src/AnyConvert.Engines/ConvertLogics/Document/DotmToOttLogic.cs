using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTM → OTT.</summary>
public sealed class DotmToOttLogic : ConversionPairLogicBase
{
    public override string From => "dotm";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTM to OTT";
}
