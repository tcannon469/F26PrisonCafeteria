using UnrealBuildTool;

public class PrisonCafeteriaREDUXServerTarget : TargetRules
{
	public PrisonCafeteriaREDUXServerTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Server;
		ExtraModuleNames.Add("PrisonCafeteriaREDUX");
	}
}
