using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ABW → DOTM.</summary>
public sealed class AbwToDotmLogic : ConversionPairLogicBase
{
    public override string From => "abw";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ABW to DOTM";
}
