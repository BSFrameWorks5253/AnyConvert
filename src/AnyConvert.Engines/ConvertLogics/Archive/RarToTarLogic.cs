using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → TAR.</summary>
public sealed class RarToTarLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to TAR";
}
