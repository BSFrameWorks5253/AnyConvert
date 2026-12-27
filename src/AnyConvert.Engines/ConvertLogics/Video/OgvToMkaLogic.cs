using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MKA.</summary>
public sealed class OgvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MKA";
}
