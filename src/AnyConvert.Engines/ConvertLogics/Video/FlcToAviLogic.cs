using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AVI.</summary>
public sealed class FlcToAviLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AVI";
}
