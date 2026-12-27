using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → TAR.GZ.</summary>
public sealed class ZToTgzLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to TAR.GZ";
}
