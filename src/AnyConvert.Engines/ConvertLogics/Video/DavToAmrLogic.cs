using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → AMR.</summary>
public sealed class DavToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to AMR";
}
