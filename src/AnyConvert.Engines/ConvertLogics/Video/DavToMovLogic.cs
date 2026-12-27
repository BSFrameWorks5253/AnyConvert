using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MOV.</summary>
public sealed class DavToMovLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MOV";
}
