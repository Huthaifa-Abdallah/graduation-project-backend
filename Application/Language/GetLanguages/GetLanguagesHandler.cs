using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;

namespace Application.Language.GetLanguages
{
    public class GetLanguagesHandler
    {
        private readonly ILanguageRepository _repo;

        public GetLanguagesHandler(ILanguageRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<LanguageResponse>> Handle(CancellationToken ct)
        {
            var languages = await _repo.GetAllAsync(ct);
            var responses = new List<LanguageResponse>();

            foreach (var lang in languages)
            {
                var count = await _repo.GetBookCountAsync(lang.Id, ct);
                responses.Add(new LanguageResponse(lang.Id, lang.Name, count));
            }

            return responses.OrderBy(r => r.Name).ToList();
        }
    }
}
