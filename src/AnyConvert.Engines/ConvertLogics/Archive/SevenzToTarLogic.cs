using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → TAR.</summary>
public sealed class SevenzToTarLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to TAR";
}
