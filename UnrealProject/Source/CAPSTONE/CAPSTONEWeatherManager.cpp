#include "CAPSTONEWeatherManager.h"

void UCAPSTONEWeatherManager::RollWeather()
{
    float R = FMath::FRand();
    if (R < HeavyRainChance) CurrentWeather = EWeatherType::HeavyRain;
    else if (R < HeavyRainChance + LightRainChance) CurrentWeather = EWeatherType::LightRain;
    else CurrentWeather = EWeatherType::Sunny;

    bSchoolCanceled = bWorkCanceled = bFloodLevel1 = bFloodLevel2 = false;
    if (CurrentWeather == EWeatherType::HeavyRain) {
        bSchoolCanceled = FMath::FRand() < CancelChance;
        bWorkCanceled = FMath::FRand() < CancelChance;
        bFloodLevel2 = true;
    } else if (CurrentWeather == EWeatherType::LightRain) bFloodLevel1 = true;

    ApplyVFX();
    OnWeatherChanged.Broadcast(CurrentWeather);
    OnCancellationAnnounced.Broadcast(bSchoolCanceled, bWorkCanceled);
    FString Msg = CurrentWeather==EWeatherType::HeavyRain ? FString::Printf(TEXT("ANNOUNCEMENT 6AM: School %s • 7/11 %s (60%% independent)"), bSchoolCanceled?TEXT("CANCELED"):TEXT("OPEN"), bWorkCanceled?TEXT("CANCELED"):TEXT("OPEN"))
        : CurrentWeather==EWeatherType::LightRain ? TEXT("ANNOUNCEMENT: Classes OPEN • 7/11 OPEN • Gear: Umbrella OK") : TEXT("ANNOUNCEMENT: Sunny - No gear needed");
    UE_LOG(LogTemp, Log, TEXT("%s | FloodLv2:%d"), *Msg, bFloodLevel2);
}

void UCAPSTONEWeatherManager::ApplyVFX()
{
    // In Blueprint, activate Niagara systems and move flood plane
    if (FloodWaterPlane) {
        FVector Pos = FloodWaterPlane->GetActorLocation();
        if (bFloodLevel2) Pos.Z = 20.f;
        else if (bFloodLevel1) Pos.Z = -15.f;
        else Pos.Z = -60.f;
        FloodWaterPlane->SetActorLocation(Pos);
        FloodWaterPlane->SetActorHiddenInGame(!(bFloodLevel1||bFloodLevel2));
    }
}

bool UCAPSTONEWeatherManager::CanGoOutside(bool bHasUmbrella, bool bHasRaincoat) const
{
    if (CurrentWeather==EWeatherType::HeavyRain) return bHasRaincoat;
    if (CurrentWeather==EWeatherType::LightRain) return bHasUmbrella;
    return true;
}

FString UCAPSTONEWeatherManager::GetGearRequirementText() const
{
    if (CurrentWeather==EWeatherType::HeavyRain) return TEXT("Gear: RAINCOAT REQUIRED • Umbrella = Sick");
    if (CurrentWeather==EWeatherType::LightRain) return TEXT("Gear: Umbrella OK");
    return TEXT("Gear: No rain");
}
