using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → M4R.</summary>
public sealed class OgvToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to M4R";
}
