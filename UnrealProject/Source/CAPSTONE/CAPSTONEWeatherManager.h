// CAPSTONEWeatherManager.h - Port of Unity WeatherManager.cs:137
// HeavyRain 30% -> 60% independent cancel School/Work at 6AM, Flood Lv2
#pragma once
#include "CoreMinimal.h"
#include "UObject/NoExportTypes.h"
#include "NiagaraSystem.h"
#include "CAPSTONEWeatherManager.generated.h"

UENUM(BlueprintType) enum class EWeatherType : uint8 { Sunny, LightRain, HeavyRain };

DECLARE_DYNAMIC_MULTICAST_DELEGATE_OneParam(FOnWeatherChanged, EWeatherType, NewWeather);
DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOnCancellationAnnounced, bool, SchoolCanceled, bool, WorkCanceled);

UCLASS(Blueprintable)
class CAPSTONE_API UCAPSTONEWeatherManager : public UObject
{
    GENERATED_BODY()
public:
    UPROPERTY(BlueprintReadOnly) EWeatherType CurrentWeather = EWeatherType::Sunny;
    UPROPERTY(BlueprintReadOnly) bool bFloodLevel1 = false;
    UPROPERTY(BlueprintReadOnly) bool bFloodLevel2 = false;
    UPROPERTY(BlueprintReadOnly) bool bSchoolCanceled = false;
    UPROPERTY(BlueprintReadOnly) bool bWorkCanceled = false;

    UPROPERTY(EditAnywhere, meta=(ClampMin="0",ClampMax="1")) float HeavyRainChance = 0.3f;
    UPROPERTY(EditAnywhere, meta=(ClampMin="0",ClampMax="1")) float LightRainChance = 0.3f;
    UPROPERTY(EditAnywhere, meta=(ClampMin="0",ClampMax="1")) float CancelChance = 0.6f;

    // Niagara rain + flood plane (photoreal)
    UPROPERTY(EditAnywhere, BlueprintReadWrite) UNiagaraSystem* RainNiagaraLight;
    UPROPERTY(EditAnywhere, BlueprintReadWrite) UNiagaraSystem* RainNiagaraHeavy;
    UPROPERTY(EditAnywhere, BlueprintReadWrite) AActor* FloodWaterPlane; // Move Y -0.6 -> 0.2

    UPROPERTY(BlueprintAssignable) FOnWeatherChanged OnWeatherChanged;
    UPROPERTY(BlueprintAssignable) FOnCancellationAnnounced OnCancellationAnnounced;

    UFUNCTION(BlueprintCallable) void RollWeather(); // Called at 6AM
    UFUNCTION(BlueprintCallable) void ApplyVFX();
    UFUNCTION(BlueprintPure) bool RequiresRaincoat() const { return CurrentWeather==EWeatherType::HeavyRain; }
    UFUNCTION(BlueprintPure) bool RequiresUmbrella() const { return CurrentWeather!=EWeatherType::Sunny; }
    UFUNCTION(BlueprintPure) bool CanGoOutside(bool bHasUmbrella, bool bHasRaincoat) const;
    UFUNCTION(BlueprintPure) FString GetGearRequirementText() const;
};
