using TCGDex.Sdk;

namespace TestProject1;

public class TcgDexClientTest : IClassFixture<TestFixture>
{
    private readonly TestFixture _fixture;
    private readonly ITcgDexClient _tcgDexClient;

    public TcgDexClientTest(TestFixture fixture)
    {
        _fixture = fixture;
        _tcgDexClient = _fixture.TcgDexClient;
    }
    
    [Fact]
    public async Task Called_GetCards_ShouldRetrieveCorrectly()
    {
        // sut
        var queryOps = new QueryOperations()
            .Paginate(1, 10);
        var cards = await _tcgDexClient.GetCards(queryOps);
        
        // assert
        Assert.NotNull(cards);
        Assert.NotEmpty(cards);
        Assert.Equal(10, cards.Length);
        Assert.All(cards, c =>
        {
            Assert.NotNull(c.Id);
            Assert.NotNull(c.LocalId);
            Assert.NotNull(c.Name);
        });
    }
    
    [Fact]
    public async Task Called_GetSeries_ShouldRetrieveCorrectly()
    {
        // sut
        var queryOps = new QueryOperations()
            .Paginate(1, 10);
        var series = await _tcgDexClient.GetSeries(queryOps);
        
        // assert
        Assert.NotNull(series);
        Assert.NotEmpty(series);
        Assert.Equal(10, series.Length);
        Assert.All(series, s =>
        {
            Assert.NotNull(s.Id);
            Assert.NotNull(s.Name);
        });
    }

    [Fact]
    public async Task Called_GetSets_ShouldRetrieveCorrectly()
    {
        // sut
        var queryOps = new QueryOperations()
            .Paginate(1, 10);
        var sets = await _tcgDexClient.GetSets(queryOps);
        
        // assert
        Assert.NotNull(sets);
        Assert.NotEmpty(sets);
        Assert.Equal(10, sets.Length);
        Assert.All(sets, s =>
        {
            Assert.NotNull(s.Id);
            Assert.NotNull(s.Name);
            Assert.NotNull(s.CardCount);
            Assert.True(s.CardCount.Total > 0);
            Assert.True(s.CardCount.Official > 0);
        });
    }

    [Fact]
    public async Task Called_GetCard_ShouldRetrieveCorrectly()
    {
        // sut
        var card = await _tcgDexClient.GetCard("swsh7-1");
        
        // assert
        Assert.NotNull(card);
        Assert.Equal("1", card.LocalId);
        Assert.Equal("swsh7-1", card.Id);
        Assert.NotNull(card.Abilities);
        Assert.NotEmpty(card.Abilities);
        Assert.NotNull(card.Abilities[0].Effect);
        Assert.NotNull(card.Abilities[0].Name);
        Assert.NotNull(card.Abilities[0].Type);
        Assert.NotNull(card.Attacks);
        Assert.NotEmpty(card.Attacks);
        Assert.NotNull(card.Attacks[0].Cost);
        Assert.NotEmpty(card.Attacks[0].Cost);
        Assert.NotNull(card.Attacks[0].Damage);
        Assert.Null(card.Attacks[0].Effect);
        Assert.NotNull(card.Attacks[0].Name);
        Assert.Null(card.Boosters);
        Assert.NotNull(card.Category);
        Assert.NotNull(card.Description);
        Assert.NotNull(card.DexId);
        Assert.NotNull(card.DexId);
        Assert.NotEmpty(card.DexId);
        Assert.Null(card.Effect);
        Assert.Null(card.EnergyType);
        Assert.Null(card.EvolveFrom);
        Assert.NotNull(card.Hp);
        Assert.NotNull(card.Illustrator);
        Assert.NotNull(card.ImageBaseUrl);
        Assert.Null(card.Item);
        Assert.NotNull(card.Legal);
        Assert.True(card.Legal.Expanded);
        Assert.False(card.Legal.Standard);
        Assert.Null(card.Level);
        Assert.NotNull(card.Name);
        Assert.NotNull(card.Rarity);
        Assert.NotNull(card.RegulationMark);
        Assert.Null(card.Resistances);
        Assert.NotNull(card.Retreat);
        Assert.NotNull(card.Set);
        Assert.NotNull(card.Set.CardCount);
        Assert.Null(card.Set.CardCount.FirstEd);
        Assert.Equal(0, card.Set.CardCount.Holo);
        Assert.Equal(0, card.Set.CardCount.Normal);
        Assert.Equal(203, card.Set.CardCount.Official);
        Assert.Equal(0, card.Set.CardCount.Reverse);
        Assert.Equal(237, card.Set.CardCount.Total);
        Assert.Null(card.Set.Cards);
        Assert.NotNull(card.Set.Id);
        Assert.NotNull(card.Set.LogoBaseUrl);
        Assert.NotNull(card.Set.Name);
        Assert.NotNull(card.Set.SymbolBaseUrl);
        Assert.Null(card.Set.Legal);
        Assert.Null(card.Set.ReleaseDate);
        Assert.Null(card.Set.Serie);
        Assert.Null(card.Set.TcgOnline);
        Assert.NotNull(card.Stage);
        Assert.Null(card.Suffix);
        Assert.Null(card.TrainerType);
        Assert.NotNull(card.Types);
        Assert.NotEmpty(card.Types);
        Assert.NotNull(card.Variants);
        Assert.False(card.Variants.FirstEdition);
        Assert.False(card.Variants.Holo);
        Assert.True(card.Variants.Normal);
        Assert.True(card.Variants.Reverse);
        Assert.False(card.Variants.WPromo);
        Assert.NotNull(card.Weaknesses);
        Assert.NotEmpty(card.Weaknesses);
        Assert.NotNull(card.Weaknesses[0].Type);
        Assert.NotNull(card.Weaknesses[0].Value);
    }
    
    [Fact]
    public async Task Called_GetSet_ShouldRetrieveCorrectly()
    {
        var set = await _tcgDexClient.GetSet("swsh7");
        Assert.NotNull(set);
        Assert.Equal("swsh7", set.Id);
        Assert.Equal("swsh", set.Serie.Id);
        Assert.NotNull(set.CardCount);
        Assert.Equal(0, set.CardCount.FirstEd);
        Assert.True(set.CardCount.Holo > 0);
        Assert.True(set.CardCount.Normal > 0);
        Assert.True(set.CardCount.Official > 0);
        Assert.True(set.CardCount.Reverse > 0);
        Assert.True(set.CardCount.Total > 0);
        Assert.NotNull(set.Cards);
        Assert.NotEmpty(set.Cards);
        Assert.All(set.Cards, c =>
        {
            Assert.NotNull(c.Id);
            Assert.NotNull(c.LocalId);
            Assert.NotNull(c.Name);
        });
        Assert.NotNull(set.Legal);
        Assert.True(set.Legal.Expanded);
        Assert.False(set.Legal.Standard);
        Assert.NotNull(set.LogoBaseUrl);
        Assert.NotNull(set.Name);
        Assert.NotNull(set.ReleaseDate);
        Assert.NotNull(set.Serie);
        Assert.Null(set.Serie.LogoBaseUrl);
        Assert.NotNull(set.Serie.Name);
        Assert.NotNull(set.SymbolBaseUrl);
        Assert.NotNull(set.TcgOnline);
    }
    
    [Fact]
    public async Task Called_GetSerie_ShouldRetrieveCorrectly()
    {
        var serie = await _tcgDexClient.GetSerie("swsh");
        Assert.NotNull(serie);
        Assert.Equal("swsh", serie.Id);
        Assert.NotNull(serie.LogoBaseUrl);
        Assert.NotNull(serie.Name);
        Assert.NotNull(serie.Sets);
        Assert.NotEmpty(serie.Sets);
        Assert.All(serie.Sets, s =>
        {
            Assert.NotNull(s.CardCount);
            Assert.NotNull(s.Id);
            Assert.NotNull(s.LogoBaseUrl);
            Assert.NotNull(s.Name);
        });
        Assert.NotNull(serie.ReleaseDate);
        Assert.NotNull(serie.FirstSet);
        Assert.NotNull(serie.FirstSet.CardCount);
        Assert.True(serie.FirstSet.CardCount.Official > 0);
        Assert.True(serie.FirstSet.CardCount.Total > 0);
        Assert.NotNull(serie.FirstSet.Id);
        Assert.NotNull(serie.FirstSet.LogoBaseUrl);
        Assert.NotNull(serie.FirstSet.Name);
        Assert.NotNull(serie.FirstSet.SymbolBaseUrl);
        
        Assert.NotNull(serie.LastSet);
        Assert.NotNull(serie.LastSet.CardCount);
        Assert.True(serie.LastSet.CardCount.Official > 0);
        Assert.True(serie.LastSet.CardCount.Total > 0);
        Assert.NotNull(serie.LastSet.Id);
        Assert.NotNull(serie.LastSet.LogoBaseUrl);
        Assert.NotNull(serie.LastSet.Name);
        Assert.NotNull(serie.LastSet.SymbolBaseUrl);
    }
    
    [Fact]
    public async Task Called_MiscellaneousLists_ShouldRetrieveCorrectly()
    {
        var queryOps = new QueryOperations()
            .Paginate(1, 10);
        
        var variants = await _tcgDexClient.GetVariants();
        Assert.NotNull(variants);
        Assert.NotEmpty(variants);
        
        var stringList = await _tcgDexClient.GetVariants();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetTrainerTypes();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetSuffixes();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetStages();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetRegulationMarks();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetEnergyTypes();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetTypes();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetCategories();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetRarities();
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        stringList = await _tcgDexClient.GetIllustrators(queryOps);
        Assert.NotNull(stringList);
        Assert.NotEmpty(stringList);
        
        var intList = await _tcgDexClient.GetDexIds(queryOps);
        Assert.NotNull(intList);
        Assert.NotEmpty(intList);
        
        intList = await _tcgDexClient.GetRetreats();
        Assert.NotNull(intList);
        Assert.NotEmpty(intList);
        
        intList = await _tcgDexClient.GetHPs();
        Assert.NotNull(intList);
        Assert.NotEmpty(intList);
    }
}