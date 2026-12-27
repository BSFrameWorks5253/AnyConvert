using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → FODT.</summary>
public sealed class DwfxToFodtLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to FODT";
}
