using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MKA.</summary>
public sealed class FlcToMkaLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MKA";
}
