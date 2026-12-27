using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → ODP.</summary>
public sealed class KeyToOdpLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "odp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to ODP";
}
