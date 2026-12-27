using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → DOC.</summary>
public sealed class DwfxToDocLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to DOC";
}
