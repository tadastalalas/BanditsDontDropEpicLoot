using System.Collections.Generic;
using BanditsDontDropEpicLoot.Core;
using BanditsDontDropEpicLoot.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace BanditsDontDropEpicLoot.Models;

// BDDEL-FEATURE: Bandit loot loses its Fine / Masterwork / Legendary quality unless allowed | gate: setting:AllowFine/AllowMasterwork/AllowLegendary | Wrapper: wraps the active BattleRewardModel (Default, Story Mode, War Sails or another mod's) and strips the quality from the item it picked
internal class BddelBattleRewardModel : BattleRewardModel
{
    // Shows the model chain below this one in the log (compat reports).
    internal string BaseModelName => BaseModel?.GetType().FullName ?? "null";

    public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue)
    {
        EquipmentElement result = BaseModel.GetLootedItemFromTroop(character, targetValue);
        if (character == null || result.ItemModifier == null) return result;
        if (!LootRules.IsRestricted(character, result.ItemModifier.ItemQuality)) return result;

        if (ModSettings.LoggingEnabled) BddelLog.Debug("Removed " + result.ItemModifier.ItemQuality + " from " + result.Item?.StringId + " looted from " + character.StringId + ".");
        return new EquipmentElement(result.Item, null, null, false);
    }

    public override float GetBannerLootChanceFromDefeatedHero(Hero defeatedHero) =>
        BaseModel.GetBannerLootChanceFromDefeatedHero(defeatedHero);

    public override ItemObject GetBannerRewardForWinningMapEvent(MapEvent mapEvent) =>
        BaseModel.GetBannerRewardForWinningMapEvent(mapEvent);

    public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero) =>
        BaseModel.GetPlayerGainedRelationAmount(mapEvent, hero);

    public override ExplainedNumber CalculateRenownGain(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float renownMultiplierForWinnerSide, bool includeDescriptions) =>
        BaseModel.CalculateRenownGain(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, renownMultiplierForWinnerSide, includeDescriptions);

    public override ExplainedNumber CalculateInfluenceGain(PartyBase winnerParty, float influenceValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float influenceMultiplierForWinnerSide, bool includeDescriptions) =>
        BaseModel.CalculateInfluenceGain(winnerParty, influenceValueOfBattleForWinnerSide, contributionShareOfWinnerParty, influenceMultiplierForWinnerSide, includeDescriptions);

    public override ExplainedNumber CalculateMoraleGainVictory(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, bool includeDescriptions) =>
        BaseModel.CalculateMoraleGainVictory(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, includeDescriptions);

    public override float CalculateMoraleChangeOnRoundVictory(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner) =>
        BaseModel.CalculateMoraleChangeOnRoundVictory(party, partySide, roundWinner);

    public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero) =>
        BaseModel.CalculateGoldLossAfterDefeat(partyLeaderHero);

    public override float GetExpectedLootedItemValueFromCasualty(Hero winnerPartyLeaderHero, CharacterObject casualtyCharacter) =>
        BaseModel.GetExpectedLootedItemValueFromCasualty(winnerPartyLeaderHero, casualtyCharacter);

    public override int CalculatePlunderedGoldAmountFromDefeatedParty(PartyBase defeatedParty) =>
        BaseModel.CalculatePlunderedGoldAmountFromDefeatedParty(defeatedParty);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.GetLootGoldChances(winnerParties);

    public override float GetMainPartyMemberScatterChance() =>
        BaseModel.GetMainPartyMemberScatterChance();

    public override float GetAITradePenalty() =>
        BaseModel.GetAITradePenalty();

    public override void GetCaptureMemberChancesForWinnerParties(MapEvent endedMapEvent, MBReadOnlyList<MapEventParty> winnerParties, out MBList<KeyValuePair<MapEventParty, float>> woundedMemberChances, out MBList<KeyValuePair<MapEventParty, float>> healthyMemberChances) =>
        BaseModel.GetCaptureMemberChancesForWinnerParties(endedMapEvent, winnerParties, out woundedMemberChances, out healthyMemberChances);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement) =>
        BaseModel.GetLootPrisonerChances(winnerParties, prisonerElement);

    public override MBList<KeyValuePair<MapEventParty, float>> GetLootItemChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty) =>
        BaseModel.GetLootItemChancesForWinnerParties(winnerParties, defeatedParty);

    public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootCasualtyChances(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty) =>
        BaseModel.GetLootCasualtyChances(winnerParties, defeatedParty);

    public override float CalculateShipDamageAfterDefeat(Ship ship) =>
        BaseModel.CalculateShipDamageAfterDefeat(ship);

    public override MBReadOnlyList<KeyValuePair<Ship, MapEventParty>> DistributeDefeatedPartyShipsAmongWinners(MapEvent mapEvent, MBReadOnlyList<Ship> shipsToLoot, MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.DistributeDefeatedPartyShipsAmongWinners(mapEvent, shipsToLoot, winnerParties);

    public override float GetSunkenShipMoraleEffect(PartyBase shipOwner, Ship ship) =>
        BaseModel.GetSunkenShipMoraleEffect(shipOwner, ship);

    public override float GetShipSiegeEngineHitMoraleEffect(Ship ship, SiegeEngineType siegeEngineType) =>
        BaseModel.GetShipSiegeEngineHitMoraleEffect(ship, siegeEngineType);

    public override Figurehead GetFigureheadLoot(MBReadOnlyList<MapEventParty> defeatedParties, PartyBase defeatedSideLeaderParty) =>
        BaseModel.GetFigureheadLoot(defeatedParties, defeatedSideLeaderParty);

    public override MBReadOnlyList<MapEventParty> GetWinnerPartiesThatCanPlunderGoldFromShips(MBReadOnlyList<MapEventParty> winnerParties) =>
        BaseModel.GetWinnerPartiesThatCanPlunderGoldFromShips(winnerParties);

    public override bool CanTroopBeTakenPrisoner(CharacterObject troop) =>
        BaseModel.CanTroopBeTakenPrisoner(troop);
}
