using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → OTT.</summary>
public sealed class DwfxToOttLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to OTT";
}
