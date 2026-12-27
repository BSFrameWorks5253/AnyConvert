using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → TAR.</summary>
public sealed class AlzToTarLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to TAR";
}
