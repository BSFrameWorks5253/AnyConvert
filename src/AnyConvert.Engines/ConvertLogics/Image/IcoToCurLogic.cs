using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → CUR.</summary>
public sealed class IcoToCurLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to CUR";
}
