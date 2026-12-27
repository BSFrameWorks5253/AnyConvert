using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTF → OTF.</summary>
public sealed class TtfToOtfLogic : ConversionPairLogicBase
{
    public override string From => "ttf";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTF to OTF";
}
