using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → MKA.</summary>
public sealed class NovToMkaLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to MKA";
}
