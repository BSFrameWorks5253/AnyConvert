using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for MacWrite → OTT.</summary>
public sealed class McwToOttLogic : ConversionPairLogicBase
{
    public override string From => "mcw";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "MacWrite to OTT";
}
