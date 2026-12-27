using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for FBX → Studiomdl data (SMD).</summary>
public sealed class FbxToSmdLogic : ConversionPairLogicBase
{
    public override string From => "fbx";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "FBX to Studiomdl data (SMD)";
}
