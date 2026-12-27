using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → DOTM.</summary>
public sealed class DwfxToDotmLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to DOTM";
}
