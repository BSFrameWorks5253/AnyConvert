using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MKA.</summary>
public sealed class NutToMkaLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MKA";
}
