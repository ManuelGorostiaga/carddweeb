using CornDome.Api.Models;
using CornDome.Common;
using CornDome.Common.Repository;
using CornDome.Models;
using CornDome.Models.Main;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace CornDome.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DecksController(IDeckRepository deckRepository, ILogEntryRepository logEntryRepository, ICardRepository cardRepository) : ControllerBase
    {
        [HttpDelete("{deckId}")]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveDeck(int deckId)
        {
            var deck = deckRepository.GetDeck(deckId);
            if (deck == null || deck.UserId != AppConstants.DEFAULT_LOCAL_USER_ID)
            {
                return NotFound();
            }

            var success = deckRepository.DeleteDeck(deckId);
            if (success)
            {
                return NoContent();
            }

            return BadRequest();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrUpdateDeck([FromBody] SaveDeckRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid deck data.",
                    errors = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            x => x.Key,
                            x => x.Value!.Errors.Select(e => e.ErrorMessage)
                        )
                });
            }

            var whereDidIFail = "";
            var isSuccess = false;
            int savedDeckId = 0;

            if (request.DeckId.HasValue)
            {
                var deck = deckRepository.GetDeck(request.DeckId.Value);
                if (deck != null && deck.UserId == AppConstants.DEFAULT_LOCAL_USER_ID)
                {
                    isSuccess = deckRepository.ChangeDeckSettings(deck.Id, DeckVisibility.Invisible, request.Description, request.IconId, request.DeckName);
                    if (!isSuccess)
                        whereDidIFail += "Changing deck settings;";

                    isSuccess = deckRepository.ChangeDeckValue(deck.Id, request.DeckContent);
                    if (!isSuccess)
                        whereDidIFail += "Changing deck value;";

                    savedDeckId = deck.Id;
                }
                else
                {
                    var newDeck = new Deck()
                    {
                        Created = DateTime.Now,
                        DeckString = request.DeckContent,
                        DeckName = request.DeckName,
                        Description = request.Description,
                        IconCardId = request.IconId,
                        Modified = DateTime.Now,
                        UserId = AppConstants.DEFAULT_LOCAL_USER_ID,
                        Visibility = DeckVisibility.Invisible
                    };
                    isSuccess = deckRepository.AddDeck(newDeck);
                    savedDeckId = newDeck.Id;

                    if (!isSuccess)
                        whereDidIFail += "Saving new private deck;";
                }
            }
            else
            {
                var newDeck = new Deck()
                {
                    Created = DateTime.Now,
                    DeckString = request.DeckContent,
                    DeckName = request.DeckName,
                    Description = request.Description,
                    IconCardId = request.IconId,
                    Modified = DateTime.Now,
                    UserId = AppConstants.DEFAULT_LOCAL_USER_ID,
                    Visibility = DeckVisibility.Invisible
                };
                isSuccess = deckRepository.AddDeck(newDeck);
                savedDeckId = newDeck.Id;

                if (!isSuccess)
                    whereDidIFail += "Saving deck;";
            }

            if (isSuccess)
            {
                return Ok(new
                {
                    success = true,
                    message = "Deck saved successfully.",
                    deckId = savedDeckId
                });
            }

            await logEntryRepository.InsertAsync(new LogEntry()
            {
                QueryString = "",
                Method = "POST",
                Path = "api/Decks",
                RemoteIp = HttpContext.Connection.RemoteIpAddress?.ToString(),
                Exception = $"{whereDidIFail} Body: {JsonConvert.SerializeObject(request)}",
                StatusCode = 400,
                UserName = "Owner",
                Timestamp = DateTime.Now,
                UserAgent = HttpContext?.Request?.Headers?.UserAgent
            });

            return BadRequest(new
            {
                success = false,
                message = "Deck did not save successfully."
            });
        }

        [HttpPost("import")]
        [ValidateAntiForgeryToken]
        public IActionResult ImportDeck([FromBody] SaveDeckRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid import data."
                });

            if (string.IsNullOrWhiteSpace(request.DeckContent))
                return BadRequest(new
                {
                    success = false,
                    message = "Deck cannot be empty."
                });

            var cards = cardRepository.GetAll();
            var importResult = DeckImporter.Import(request.DeckContent, cards);

            if (importResult.Errors.Any())
                return BadRequest(new
                {
                    success = false,
                    message = "Some cards could not be imported.",
                    errors = new Dictionary<string, IEnumerable<string>>
                    {
                        ["Card could not be found"] = importResult.Errors
                    }
                });

            if (string.IsNullOrWhiteSpace(importResult.DeckString))
                return BadRequest(new
                {
                    success = false,
                    message = "Unable to generate deck."
                });

            int heroId = -1;
            var heroIdString = importResult.DeckString.Split(';')[0];

            if (!string.IsNullOrWhiteSpace(heroIdString) && !int.TryParse(heroIdString, out heroId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "Invalid hero."
                });
            }

            var deckToSave = new Deck()
            {
                Created = DateTime.Now,
                DeckString = importResult.DeckString,
                DeckName = request.DeckName,
                Description = request.Description,
                IconCardId = heroId,
                Modified = DateTime.Now,
                UserId = AppConstants.DEFAULT_LOCAL_USER_ID,
                Visibility = DeckVisibility.Invisible
            };
            var success = deckRepository.AddDeck(deckToSave);

            if (success)
                return Ok(new
                {
                    success = true,
                    message = "Deck imported successfully.",
                    deckId = deckToSave.Id
                });

            return BadRequest(new
            {
                success = false,
                message = "Deck did not import successfully."
            });
        }
    }
}
