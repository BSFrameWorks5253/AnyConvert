using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → TAR.GZ.</summary>
public sealed class SevenzToTgzLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to TAR.GZ";
}
