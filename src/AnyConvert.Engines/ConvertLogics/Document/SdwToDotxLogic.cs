using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → DOTX.</summary>
public sealed class SdwToDotxLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to DOTX";
}
