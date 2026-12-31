using TownsOfGyul.CardData.Tests.Support;
using TownsOfGyul.Domain.Cards;
using TownsOfGyul.Domain.Game;
using TownsOfGyul.Domain.Game.Actions;
using TownsOfGyul.Domain.Game.Options;

namespace TownsOfGyul.CardData.Tests;

// What each 8th card authored in Phase 4 does in a real game, straight from the shipped seed.
public sealed class EighthCardTests
{
    private readonly CardTable _table = new CardTable();

    [Fact]
    public void Voice_of_the_father_scores_two_per_scientist_townsfolk()
    {
        _table.Building("voice of the father");
        _table.Person("engineer");
        _table.Person("chief engineer");
        _table.Person("furnace operator");

        _table.EndRound();

        Assert.Equal(4, _table.One.VictoryPoints);
    }

    [Fact]
    public void Enterance_of_the_deep_world_scores_ten_and_mills_twenty_of_your_own()
    {
        _table.Building("enterance of the deep world");
        int before = _table.One.Deck.Count;

        _table.EndRound();

        // 20 milled and 1 drawn at the next Upkeep.
        Assert.Equal(10, _table.One.VictoryPoints);
        Assert.Equal(before - 21, _table.One.Deck.Count);
        Assert.Equal(20, _table.One.Discard.Count);
    }

    [Fact]
    public void Enterance_of_the_deep_world_with_a_short_deck_loses_only_at_upkeep()
    {
        _table.Building("enterance of the deep world");
        _table.EndRound();

        _table.EndRound();

        Assert.Equal(20, _table.One.VictoryPoints);
        Assert.Equal(new GameOutcome(PlayerId.Two, GameEndReason.DeckOut), _table.State.Outcome);
    }

    [Fact]
    public void Work_harder_readies_x_used_workers_who_can_work_again()
    {
        _table.Building("furnace");
        Guid first = _table.Person("furnace operator", used: true);
        Guid second = _table.Person("furnace operator", used: true);
        int before = _table.One.Resources.Common;

        _table.Play("work harder", x: 2, targets: new[] { first, second });
        _table.OpponentPasses();

        Assert.Equal(before - 2, _table.One.Resources.Common);
        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(first));
    }

    [Fact]
    public void Work_harder_reaches_only_used_worker_townsfolk()
    {
        Guid tired = _table.Person("furnace operator", used: true);
        _table.Person("furnace operator");
        _table.Person("engineer", used: true);

        ActionOption option = _table.Option(_table.InHand("work harder"));

        Assert.Equal(new[] { tired }, option.Targets!.LegalTargetIds);
        Assert.Equal(1, option.MaxX);
    }

    [Fact]
    public void Trading_burrow_brings_an_opponents_gold_to_8th()
    {
        Guid post = _table.Building("trading post", PlayerId.Two);
        Guid burrow = _table.Building("trading burrow");

        Assert.True(_table.Activate(burrow, 0, post).Gold > 0);
        Assert.Equal(1, _table.Two.VictoryPoints);
    }

    [Fact]
    public void Irritating_polution_needs_a_heavy_scientist_and_mills_two()
    {
        _table.Person("engineer");
        Guid held = _table.InHand("irritating polution");
        Assert.Contains("capacity cost 4 or higher", _table.Refusal(new PlayCardAction(PlayerId.One, held)));

        _table.Person("chief engineer");
        int before = _table.Two.Deck.Count;
        _table.Do(new PlayCardAction(PlayerId.One, held));

        Assert.Equal(before - 2, _table.Two.Deck.Count);
        Assert.Equal(2, _table.Two.Discard.Count);
    }

    [Fact]
    public void Enhanced_furnace_needs_an_engineer()
    {
        Guid held = _table.InHand("enhanced furnace");

        Assert.Contains("'Engineer' in its name", _table.Refusal(new PlayCardAction(PlayerId.One, held)));
    }

    [Fact]
    public void Enhanced_furnace_stays_and_pays_out_only_in_rounds_it_is_activated()
    {
        _table.Building("furnace");
        _table.Person("engineer");
        Guid enhanced = _table.Play("enhanced furnace");
        _table.OpponentPasses();

        Assert.NotNull(_table.One.FindInPlay(enhanced));
        int rareBefore = _table.One.Resources.Rare;
        _table.Do(new ActivateCardAction(PlayerId.One, enhanced));
        Assert.Equal(rareBefore - 2, _table.One.Resources.Rare);

        // Revealed after the activation, and still counted at Scoring.
        _table.Building("furnace");
        _table.EndRound();
        Assert.Equal(2, _table.One.VictoryPoints);

        _table.EndRound();
        Assert.Equal(2, _table.One.VictoryPoints);
    }

    // Replacing a building can leave more townsfolk than capacity; the furnace itself takes none.
    [Fact]
    public void Enhanced_furnace_can_be_played_in_an_overfull_town()
    {
        _table.Person("engineer");
        _table.Overfill(PlayerId.One);

        Guid enhanced = _table.Play("enhanced furnace");

        Assert.NotNull(_table.One.FindInPlay(enhanced));
    }

    [Fact]
    public void Chant_of_the_father_adds_a_common_to_each_worker_for_one_round()
    {
        _table.Building("furnace");
        Guid worker = _table.Person("furnace operator");
        _table.Play("chant of the father");
        _table.OpponentPasses();

        Assert.Equal(new ResourceAmount(Common: 2), _table.Activate(worker));

        _table.EndRound();
        Assert.Equal(new ResourceAmount(Common: 1), _table.Activate(worker));
    }

    [Fact]
    public void Chant_of_the_father_does_not_make_an_idle_operator_produce()
    {
        Guid worker = _table.Person("furnace operator");
        _table.Play("chant of the father");
        _table.OpponentPasses();

        Assert.Equal(ResourceAmount.None, _table.Activate(worker));
    }

    [Fact]
    public void Technical_dominance_scores_face_up_scientist_cards_at_once()
    {
        _table.Building("stone arch dome");
        _table.Building("crystal pipeline network", faceUp: false);
        _table.Building("furnace");
        _table.Person("engineer");

        _table.Play("technical dominance");

        Assert.Equal(2, _table.One.VictoryPoints);
    }

    [Theory]
    [InlineData(0, 0, 1)]
    [InlineData(1, 1, 0)]
    public void Alternative_building_process_waives_the_named_resource(int option, int goldPaid, int commonPaid)
    {
        // A first level II building costs 1 gold and 1 common to reveal.
        Guid hidden = _table.Building("alloy", faceUp: false);
        _table.Play("alternative building process", option: option, targets: hidden);
        _table.OpponentPasses();
        ResourceAmount before = _table.One.Resources;

        _table.Do(new RevealBuildingAction(PlayerId.One, hidden));

        Assert.Equal(new ResourceAmount(goldPaid, commonPaid), before - _table.One.Resources);
    }

    [Fact]
    public void Alternative_building_process_offers_the_three_resources()
    {
        _table.Building("alloy", faceUp: false);
        Guid held = _table.InHand("alternative building process");

        ActionOption option = _table.Option(held);

        Assert.True(option.IsAvailable, option.Reason);
        Assert.Equal(new[] { ResourceKind.Gold, ResourceKind.Common, ResourceKind.Rare }, option.ResourceChoices);
    }

    [Fact]
    public void A_discount_is_not_wasted_on_a_waived_resource()
    {
        Guid hidden = _table.Building("alloy", faceUp: false);
        Guid engineer = _table.Person("engineer");
        _table.Do(new ActivateCardAction(PlayerId.One, engineer, X: 1, TargetIds: new[] { hidden }));
        _table.OpponentPasses();
        _table.Play("alternative building process", option: 0, targets: hidden);
        ResourceAmount before = _table.One.Resources;

        _table.Do(new RevealBuildingAction(PlayerId.One, hidden));

        Assert.Equal(before, _table.One.Resources);
    }

    [Fact]
    public void An_option_a_card_does_not_have_is_refused()
    {
        Guid held = _table.InHand("drilling down");

        Assert.Equal("That is not one of this card's options.", _table.Refusal(new PlayCardAction(PlayerId.One, held, ChosenOption: 1)));
    }

    [Fact]
    public void Furnace_operators_work_together()
    {
        _table.Building("furnace");
        _table.Building("furnace");
        _table.Building("furnace", faceUp: false);
        Guid first = _table.Person("furnace operator");
        Guid second = _table.Person("furnace operator");
        Guid tired = _table.Person("furnace operator", used: true);

        ResourceAmount gained = _table.Activate(first);

        // Two ready operators times two face-up furnaces.
        Assert.Equal(new ResourceAmount(Common: 4), gained);
        Assert.True(_table.One.FindInPlay(second)!.IsUsed);
        Assert.True(_table.One.FindInPlay(tired)!.IsUsed);
    }

    [Fact]
    public void Operator_supervisor_readies_a_used_operator()
    {
        Guid tired = _table.Person("furnace operator", used: true);
        Guid ready = _table.Person("furnace operator");
        Guid supervisor = _table.Person("operator supervisor");
        Assert.NotNull(_table.Refusal(new ActivateCardAction(PlayerId.One, supervisor, TargetIds: new[] { ready })));

        _table.Activate(supervisor, 0, tired);

        Assert.False(_table.One.FindInPlay(tired)!.IsUsed);
        Assert.True(_table.One.FindInPlay(supervisor)!.IsUsed);
    }

    [Fact]
    public void Chief_engineer_buys_one_vp_per_chosen_building()
    {
        Guid furnace = _table.Building("furnace");
        Guid spinner = _table.Building("lava spinner");
        Guid chief = _table.Person("chief engineer");

        ResourceAmount before = _table.One.Resources;
        _table.Do(new ActivateCardAction(PlayerId.One, chief, X: 2, TargetIds: new[] { furnace, spinner }));
        Assert.Equal(new ResourceAmount(Rare: 2), before - _table.One.Resources);

        // 1 + 1 bonus and the spinner's own 2.
        _table.EndRound();
        Assert.Equal(4, _table.One.VictoryPoints);
        _table.EndRound();
        Assert.Equal(6, _table.One.VictoryPoints);
    }

    [Fact]
    public void Father_of_the_machine_city_counts_level_two_and_three_buildings()
    {
        _table.Building("furnace");
        _table.Building("alloy");
        _table.Building("ilirith generator");
        _table.Building("lava spinner", faceUp: false);
        Guid father = _table.Person("father of the machine city");

        Assert.Equal(new ResourceAmount(Common: 2, Rare: 2), _table.Activate(father));
    }
}
