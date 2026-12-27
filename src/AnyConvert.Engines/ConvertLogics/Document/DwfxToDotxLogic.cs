using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → DOTX.</summary>
public sealed class DwfxToDotxLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to DOTX";
}
