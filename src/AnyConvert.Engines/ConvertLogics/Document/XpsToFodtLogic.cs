using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → FODT.</summary>
public sealed class XpsToFodtLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to FODT";
}
