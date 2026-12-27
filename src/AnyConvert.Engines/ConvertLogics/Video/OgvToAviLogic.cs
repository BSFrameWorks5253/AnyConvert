using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AVI.</summary>
public sealed class OgvToAviLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AVI";
}
