using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for OTF → TTF.</summary>
public sealed class OtfToTtfLogic : ConversionPairLogicBase
{
    public override string From => "otf";
    public override string To => "ttf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "OTF to TTF";
}
