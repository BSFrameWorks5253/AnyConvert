using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → TAR.</summary>
public sealed class LhaToTarLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to TAR";
}
