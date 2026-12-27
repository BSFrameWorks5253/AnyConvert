using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for LWP → ODT.</summary>
public sealed class LwpToOdtLogic : ConversionPairLogicBase
{
    public override string From => "lwp";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "LWP to ODT";
}
