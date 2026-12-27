using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → ODT.</summary>
public sealed class DwfxToOdtLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to ODT";
}
