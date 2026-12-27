using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → DOTM.</summary>
public sealed class SdwToDotmLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to DOTM";
}
