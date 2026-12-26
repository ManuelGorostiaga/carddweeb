using CornDome.Common;
using CornDome.Common.Repository;
using CornDome.Helpers;
using CornDome.Models;
using CornDome.Models.Cards;
using CornDome.Models.Main;
using Microsoft.AspNetCore.Mvc;

namespace CornDome.Pages
{
    public class DeckModel(ICardRepository cardRepository, IDeckRepository deckRepository, ICustomCardRepository customCardRepository, ILogEntryRepository logEntryRepository) : BasePageModel
    {
        public IEnumerable<Card> Cards { get; set; }
        public IEnumerable<CustomCard> CustomCards { get; set; }
        public QueryDeck QueryDeck { get; set; } = null;
        [BindProperty(Name = "id", SupportsGet = true)]
        public int? DeckId { get; set; }

        [BindProperty(Name = "gzdeck", SupportsGet = true)]
        public string GzDeck { get; set; }

        [BindProperty(Name = "deck", SupportsGet = true)]
        public string NonGZDeck { get; set; }

        public bool IsDbDeck { get; set; } = false;
        public bool IsMyDeck { get; set; } = false;
        [BindProperty]
        public string DeckName { get; set; }
        [BindProperty]
        public string Description { get; set; }
        [BindProperty]
        public DeckVisibility Visibility { get; set; }
        [BindProperty]
        public int IconCard { get; set; }
        public string Author { get; set; }
        public int AuthorId { get; set; }
        public UserIcon AuthorIcon { get; set; }

        public Deck DbDeck { get; set; }

        public async Task OnGet()
        {
            Cards = cardRepository.GetAll();
            CustomCards = await customCardRepository.GetAllPublic();

            try
            {
                BuildDeckFromQuery();
            }
            catch (Exception ex)
            {
                await logEntryRepository.InsertAsync(new LogEntry()
                {
                    Method = "OnGet",
                    StatusCode = 500,
                    UserName = null,
                    RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                    Timestamp = DateTime.UtcNow,
                    Path = "/Deck",
                    QueryString = HttpContext.Request.QueryString.ToString(),
                    UserAgent = HttpContext.Request.Headers.UserAgent,
                    Exception = $"Invalid input Gz: {GzDeck} Nongz: {NonGZDeck}, Id: {DeckId}, Referer: {HttpContext.Request.Headers.Referer}, Origin: {HttpContext.Request.Headers.Origin}\n\n {ex}"
                });
            }
        }

        private void BuildDeckFromQuery()
        {
            if (DeckId.HasValue)
            {
                Deck deck = deckRepository.GetDeck(DeckId.Value);
                if (deck != null)
                {
                    QueryDeck = QueryDeck.GetFromString(deck.DeckString, Cards, CustomCards);
                    IsMyDeck = deck.UserId == AppConstants.DEFAULT_LOCAL_USER_ID;
                    Description = deck.Description;
                    DeckName = deck.DeckName;
                    IconCard = deck.IconCardId;
                    Visibility = DeckVisibility.Invisible;
                    IsDbDeck = true;
                    DbDeck = deck;
                }
            }
            else if (!string.IsNullOrWhiteSpace(GzDeck))
            {
                QueryDeck = QueryDeck.GetDeckFromGzip(GzDeck, Cards, CustomCards);
            }
            else if (!string.IsNullOrWhiteSpace(NonGZDeck))
            {
                QueryDeck = QueryDeck.GetFromQuery(NonGZDeck, Cards, CustomCards);
            }
        }
    }
}
