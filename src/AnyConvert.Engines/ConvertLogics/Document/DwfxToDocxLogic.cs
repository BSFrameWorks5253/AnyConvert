using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → DOCX.</summary>
public sealed class DwfxToDocxLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "docx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to DOCX";
}
