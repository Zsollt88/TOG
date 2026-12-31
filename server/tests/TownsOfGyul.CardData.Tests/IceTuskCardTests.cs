using TownsOfGyul.CardData.Tests.Support;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;

namespace TownsOfGyul.CardData.Tests;

// What each Ice Tusk card authored in Phase 4 does in a real game, straight from the shipped seed.
public sealed class IceTuskCardTests
{
    private readonly CardTable _table = new CardTable();

    [Fact]
    public void Hunter_produces_a_common_per_hunter()
    {
        Guid hunter = _table.Person("hunter");
        _table.Person("hunter");

        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(hunter));
    }

    [Fact]
    public void Hunters_lodge_and_big_game_boost_every_hunt_this_round()
    {
        Guid hunter = _table.Person("hunter");
        _table.Person("hunter");
        Guid lodge = _table.Building("hunter's lodge");
        _table.Activate(lodge);
        _table.OpponentPasses();
        _table.Play("big game");

        Assert.Equal(new ResourceAmount(Common: 3, Rare: 1), _table.Activate(hunter));

        _table.EndRound();
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(hunter));
    }

    [Fact]
    public void Hunters_lodge_gives_a_lone_hunter_nothing_until_another_joins()
    {
        Guid hunter = _table.Person("hunter");
        _table.Activate(_table.Building("hunter's lodge"));
        _table.OpponentPasses();
        Assert.Equal(new ResourceAmount(Common: 1), _table.Activate(hunter));

        Guid second = _table.Person("hunter");
        Assert.Equal(new ResourceAmount(Common: 2, Rare: 1), _table.Activate(second));
    }

    [Fact]
    public void Fisher_of_dead_fish_boosts_a_hunters_ability_production()
    {
        Guid hunter = _table.Person("hunter");
        _table.Person("fisher of dead fish");

        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(hunter));
    }

    [Fact]
    public void Port_produces_a_common_per_sailor()
    {
        Guid port = _table.Building("port");
        _table.Person("sailor");
        _table.Person("sailor", used: true);
        _table.Person("captain");

        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(port));
    }

    [Fact]
    public void Glory_of_the_north_scores_five_per_merchant_townsfolk()
    {
        _table.Building("glory of the north");
        _table.Building("trading post");
        _table.Person("wanderer merchant");
        _table.Person("wanderer merchant");

        _table.EndRound();

        Assert.Equal(10, _table.One.VictoryPoints);
    }

    [Fact]
    public void Chapel_of_the_ice_scores_ten_and_the_opponent_draws()
    {
        _table.Building("chapel of the ice");
        int hand = _table.Two.Hand.Count;
        int deck = _table.Two.Deck.Count;

        _table.EndRound();

        // One card from the chapel and one from Upkeep.
        Assert.Equal(10, _table.One.VictoryPoints);
        Assert.Equal(hand + 2, _table.Two.Hand.Count);
        Assert.Equal(deck - 2, _table.Two.Deck.Count);
    }

    [Fact]
    public void Blizzard_stops_one_building_scoring_this_round()
    {
        Guid spinner = _table.Building("lava spinner", PlayerId.Two);
        _table.Building("stone arch dome", PlayerId.Two);
        _table.Play("blizzard", targets: spinner);

        _table.EndRound();
        Assert.Equal(2, _table.Two.VictoryPoints);

        _table.EndRound();
        Assert.Equal(6, _table.Two.VictoryPoints);
    }

    [Fact]
    public void Blizzard_also_cancels_a_chief_engineers_bonus()
    {
        Guid furnace = _table.Building("furnace", PlayerId.Two);
        Guid spare = _table.Building("furnace", PlayerId.Two);
        Guid chief = _table.Person("chief engineer", PlayerId.Two);
        _table.Play("blizzard", targets: furnace);
        Assert.NotNull(_table.Refusal(new ActivateCardAction(PlayerId.Two, chief, X: 1, TargetIds: new[] { furnace })));
        _table.Do(new ActivateCardAction(PlayerId.Two, chief, X: 1, TargetIds: new[] { spare }));

        // The storm hits the chosen building after the bonus was bought.
        _table.Play("blizzard", targets: spare);
        _table.EndRound();

        Assert.Equal(0, _table.Two.VictoryPoints);
    }

    [Fact]
    public void Instigate_strike_idles_only_the_picked_townsfolk_next_round()
    {
        Guid striking = _table.Person("ice fisherman", PlayerId.Two);
        Guid working = _table.Person("ice fisherman", PlayerId.Two);
        Guid hunter = _table.Person("hunter", PlayerId.Two);
        _table.Play("instigate strike", x: 2, targets: new[] { striking, hunter });

        // This round they still work.
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(striking));

        _table.EndRound();
        _table.OpponentPasses();
        Assert.Equal(ResourceAmount.None, _table.Activate(striking));
        Assert.Equal(ResourceAmount.None, _table.Activate(hunter));
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(working));

        _table.EndRound();
        _table.OpponentPasses();
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(striking));
    }

    [Fact]
    public void With_a_fair_wind_boosts_sailors()
    {
        Guid sailor = _table.Person("sailor");
        Guid fisherman = _table.Person("ice fisherman");
        _table.Play("with a fair wind");
        _table.OpponentPasses();

        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(sailor));
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(fisherman));
    }

    [Fact]
    public void Export_dominance_sells_common_for_gold_plus_one_per_merchant()
    {
        _table.Person("wanderer merchant");
        ResourceAmount before = _table.One.Resources;

        _table.Play("export dominance", x: 3);

        Assert.Equal(before.Gold + 4, _table.One.Resources.Gold);
        Assert.Equal(before.Common - 3, _table.One.Resources.Common);
    }

    [Fact]
    public void Power_of_ice_mills_two()
    {
        int before = _table.Two.Deck.Count;

        _table.Play("power of ice");

        Assert.Equal(before - 2, _table.Two.Deck.Count);
        Assert.Equal(2, _table.Two.Discard.Count);
    }

    [Fact]
    public void Sailor_boosts_only_the_picked_merchant()
    {
        Guid picked = _table.Person("wanderer merchant");
        Guid other = _table.Person("wanderer merchant");
        Guid sailor = _table.Person("sailor");

        Assert.Equal(new ResourceAmount(Common: 1), _table.Activate(sailor, 0, picked));
        _table.OpponentPasses();

        Assert.Equal(new ResourceAmount(Gold: 2, Rare: 1), _table.Activate(picked));
        Assert.Equal(new ResourceAmount(Gold: 1, Rare: 1), _table.Activate(other));
    }

    [Fact]
    public void Sailor_still_works_without_a_merchant_and_takes_at_most_one()
    {
        Guid sailor = _table.Person("sailor");
        Assert.True(_table.Option(sailor).IsAvailable);
        Assert.Equal(new ResourceAmount(Common: 1), _table.Activate(sailor));

        _table.OpponentPasses();
        Guid second = _table.Person("sailor");
        Guid[] merchants = new[] { _table.Person("wanderer merchant"), _table.Person("wanderer merchant") };
        Assert.Equal("Pick at most 1 target(s).", _table.Refusal(new ActivateCardAction(PlayerId.One, second, TargetIds: merchants)));
    }

    [Fact]
    public void Captain_readies_a_used_sailor()
    {
        Guid sailor = _table.Person("sailor", used: true);
        Guid captain = _table.Person("captain");

        _table.Activate(captain, 0, sailor);

        Assert.False(_table.One.FindInPlay(sailor)!.IsUsed);
    }

    // The bonus counts as rare whether the wind blows before or after the whisper.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Snow_whisperer_turns_common_production_into_rare(bool windFirst)
    {
        Guid sailor = _table.Person("sailor");
        Guid merchant = _table.Person("wanderer merchant");
        Guid whisperer = _table.Person("snow whisperer");
        Assert.DoesNotContain(merchant, _table.Option(whisperer).Targets!.LegalTargetIds);

        if (windFirst)
        {
            _table.Play("with a fair wind");
            _table.OpponentPasses();
            _table.Activate(whisperer, 0, sailor);
        }
        else
        {
            _table.Activate(whisperer, 0, sailor);
            _table.OpponentPasses();
            _table.Play("with a fair wind");
        }

        Assert.Equal(new ResourceAmount(Rare: 2), _table.Activate(sailor));
    }
}
