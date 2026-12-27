using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DAV → MKA.</summary>
public sealed class DavToMkaLogic : ConversionPairLogicBase
{
    public override string From => "dav";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DAV to MKA";
}
