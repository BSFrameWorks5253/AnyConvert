using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DWFx → EML.</summary>
public sealed class DwfxToEmlLogic : ConversionPairLogicBase
{
    public override string From => "dwfx";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DWFx to EML";
}
