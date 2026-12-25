using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace ExponentialClanTiers;

public class ExponentialClanTiersSubModule : MBSubModuleBase
{
    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);

        if (game.GameType is Campaign && gameStarterObject is CampaignGameStarter campaignStarter)
        {
            campaignStarter.AddModel(new ExponentialClanTierModel());
            campaignStarter.AddModel(new ExponentialPartySizeLimitModel());
        }
    }
}

public class ExponentialClanTierModel : DefaultClanTierModel
{
    // --- Tune exponential gain here ---
    private const double MidGameGrowthRate = 1.20;   // Tiers 7-20 multiplier per tier
    private const double LateGameGrowthRate = 1.24;  // Tiers 21-50 multiplier per tier (the wall)
    private const int SlowdownTier = 20;             // Tier where the steeper curve kicks in
    // ----------------------------------

    public override int MaxClanTier => 50;

    public override int GetRequiredRenownForTier(int tier)
    {
        if (tier <= 0) return 0;

        double required;
        if (tier <= 6)
        {
            required = tier switch
            {
                1 => 50,
                2 => 150,
                3 => 350,
                4 => 900,
                5 => 2350,
                _ => 6150
            };
        }
        else if (tier <= SlowdownTier)
        {
            required = 6150.0 * Math.Pow(MidGameGrowthRate, tier - 6);
        }
        else
        {
            double slowdownBase = 6150.0 * Math.Pow(MidGameGrowthRate, SlowdownTier - 6);
            required = slowdownBase * Math.Pow(LateGameGrowthRate, tier - SlowdownTier);
        }

        return (int)Math.Min(Math.Round(required), int.MaxValue / 2.0);
    }

    public override int GetCompanionLimit(Clan clan)
    {
        if (clan == null) return 0;
        const int baseCompanions = 3;
        return baseCompanions + (clan.Tier / 4);
    }

    public override int GetPartyLimitForTier(Clan clan, int clanTier)
    {
        const int baseParties = 1;
        return baseParties + (clanTier / 6);
    }
}

public class ExponentialPartySizeLimitModel : DefaultPartySizeLimitModel
{
    private static readonly TextObject BonusText = new("Exponential Clan Tier");

    public override ExplainedNumber GetPartyMemberSizeLimit(
        PartyBase party,
        bool isCurrentlyAtSea,
        bool includeDescriptions = false)
    {
        var result = base.GetPartyMemberSizeLimit(party, isCurrentlyAtSea, includeDescriptions);
        var tier = party?.LeaderHero?.Clan?.Tier ?? 0;

        if (tier > 0)
        {
            var bonus = (float)Math.Round(Math.Pow(tier, 1.35) * 3.0);
            result.Add(bonus, BonusText);
        }

        return result;
    }
}