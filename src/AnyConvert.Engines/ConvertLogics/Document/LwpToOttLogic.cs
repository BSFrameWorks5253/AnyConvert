using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → OTT.</summary>
public sealed class LwpToOttLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to OTT";
}
