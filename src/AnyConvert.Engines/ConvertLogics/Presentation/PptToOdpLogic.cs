using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPT → ODP.</summary>
public sealed class PptToOdpLogic : ConversionPairLogicBase
{
    public override string From => "ppt";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPT to ODP";
}
