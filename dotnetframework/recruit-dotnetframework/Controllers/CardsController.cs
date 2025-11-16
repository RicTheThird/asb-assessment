using recruit_dotnetframework.Abstractions;
using recruit_dotnetframework.Contracts;
using System.Web.Http;

namespace recruit_dotnetframework.Controllers
{
    [RoutePrefix("cards")]
    public class CardsController : ApiController
    {
        private readonly ICardService _cardService;

        public CardsController(ICardService cardValidationService)
        {
            _cardService = cardValidationService;
        }

        [HttpPost, Route("validate")]
        public IHttpActionResult Validate(CardRequest cardRequest)
        {
            var result = _cardService.Validate(cardRequest);
            return Ok(result);
        }

        [HttpPost, Route("save")]
        public IHttpActionResult Save(CardRequest cardRequest)
        {
            var result = _cardService.Save(cardRequest);
            return Ok(result);
        }
    }
}