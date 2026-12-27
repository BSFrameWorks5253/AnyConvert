using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → DOTX.</summary>
public sealed class AbwToDotxLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to DOTX";
}
