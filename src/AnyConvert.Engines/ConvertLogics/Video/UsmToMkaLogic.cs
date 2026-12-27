using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MKA.</summary>
public sealed class UsmToMkaLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MKA";
}
