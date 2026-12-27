using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → BZ2.</summary>
public sealed class TgzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to BZ2";
}
