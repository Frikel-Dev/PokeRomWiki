using PokeRomWiki.BusinessLogic.Helpers.Constants;

namespace PokeRomWiki.BusinessLogic.ViewModels
{
    public class ResponseVM<T>
    {
        public List<T>? Response { get; set; }
        public ResponseCode? ResponseCode { get; set; }
        public string? Message { get; set; }
        public string? Code { get; set; }
    }
}
