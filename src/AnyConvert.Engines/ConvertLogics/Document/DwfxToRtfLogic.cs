using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → RTF.</summary>
public sealed class DwfxToRtfLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to RTF";
}
