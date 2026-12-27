using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → TAR.BZ2.</summary>
public sealed class TgzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to TAR.BZ2";
}
