using System;
using CorporateTranslator.Api.Models.Requests;
using CorporateTranslator.Api.Models.Responses;

namespace CorporateTranslator.Api.Services.Translation;

public interface ITranslationService
{
    public Task<TranslationResponse> TranslateText(
        TranslationRequest request,
        CancellationToken cancellationToken = default);
}
