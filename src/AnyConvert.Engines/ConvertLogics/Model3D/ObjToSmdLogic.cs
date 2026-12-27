using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → Studiomdl data (SMD).</summary>
public sealed class ObjToSmdLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to Studiomdl data (SMD)";
}
