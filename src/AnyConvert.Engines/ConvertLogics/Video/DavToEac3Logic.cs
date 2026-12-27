using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → E-AC3.</summary>
public sealed class DavToEac3Logic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to E-AC3";
}
