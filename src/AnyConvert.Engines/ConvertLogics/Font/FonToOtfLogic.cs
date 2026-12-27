using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for FON → OTF.</summary>
public sealed class FonToOtfLogic : ConversionPairLogicBase
{
    public override string From => "fon";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "FON to OTF";
}
