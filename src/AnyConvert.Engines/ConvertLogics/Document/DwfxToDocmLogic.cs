using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → DOCM.</summary>
public sealed class DwfxToDocmLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to DOCM";
}
