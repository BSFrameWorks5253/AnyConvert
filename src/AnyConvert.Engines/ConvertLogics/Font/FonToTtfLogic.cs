using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for FON → TTF.</summary>
public sealed class FonToTtfLogic : ConversionPairLogicBase
{
    public override string From => "fon";
    public override string To => "ttf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "FON to TTF";
}
