// CAPSTONETimeManager.h - Port of Unity TimeManager.cs:110
// 10min day 06:00-22:00 = 960 game mins in 600 real secs (1.6x), On6AMCheck for Weather roll
#pragma once
#include "CoreMinimal.h"
#include "UObject/NoExportTypes.h"
#include "CAPSTONETimeManager.generated.h"

DECLARE_DYNAMIC_MULTICAST_DELEGATE_TwoParams(FOnTimeChanged, int32, Hour, int32, Minute);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOnDayChanged);
DECLARE_DYNAMIC_MULTICAST_DELEGATE(FOn6AMCheck);

UENUM(BlueprintType)
enum class EDayOfWeek : uint8 { MON, TUE, WED, THU, FRI, SAT, SUN };

UCLASS(Blueprintable, BlueprintType)
class CAPSTONE_API UCAPSTONETimeManager : public UObject
{
    GENERATED_BODY()
public:
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="10min Day") float DayLengthRealSeconds = 600.f;
    UPROPERTY(EditAnywhere, BlueprintReadWrite) int32 DayStartHour = 6;
    UPROPERTY(EditAnywhere, BlueprintReadWrite) int32 DayEndHour = 22;
    UPROPERTY(EditAnywhere, BlueprintReadWrite) float GameMinutesPerRealSecond = 1.6f; // 960/600

    UPROPERTY(BlueprintReadOnly) float CurrentGameMinutes = 360.f; // 6AM
    UPROPERTY(BlueprintReadOnly) int32 CurrentDay = 1;
    UPROPERTY(BlueprintReadOnly) EDayOfWeek DayOfWeek = EDayOfWeek::TUE;

    UPROPERTY(BlueprintAssignable) FOnTimeChanged OnTimeChanged;
    UPROPERTY(BlueprintAssignable) FOnDayChanged OnDayChanged;
    UPROPERTY(BlueprintAssignable) FOn6AMCheck On6AMCheck;

    void Tick(float DeltaSeconds); // Call from GameMode Tick
    void SleepToNextDay();
    void AddGameMinutes(float Minutes); // Bus 15 Walk 45
    FString GetTimeString() const; // "10:24 AM • TUE"
    bool IsLate(int32 SchedHour, int32 SchedMin, int32 Grace=5) const;
    int32 MinutesUntil(int32 Hour, int32 Min) const;

private:
    float LastMinute = -1;
    int32 DayIndex = 1;
};
