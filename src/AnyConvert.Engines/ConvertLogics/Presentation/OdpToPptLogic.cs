using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for ODP → PPT.</summary>
public sealed class OdpToPptLogic : ConversionPairLogicBase
{
    public override string From => "odp";
    public override string To => "ppt";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "ODP to PPT";
}
