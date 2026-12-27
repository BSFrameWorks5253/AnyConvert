using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MKA.</summary>
public sealed class DvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MKA";
}
