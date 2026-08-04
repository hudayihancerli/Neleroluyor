using FluentValidation;
using NelerOluyor.Shared.DTOs;

namespace NelerOluyor.Backend.Infrastructure.Validators;

public class CreateCommentRequestValidator : AbstractValidator<CreateCommentRequest>
{
    public CreateCommentRequestValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("URL boş olamaz.")
            .MaximumLength(2048).WithMessage("URL 2048 karakterden uzun olamaz.");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Yorum içeriği boş olamaz.")
            .MinimumLength(2).WithMessage("Yorum en az 2 karakter olmalıdır.")
            .MaximumLength(4000).WithMessage("Yorum 4000 karakterden uzun olamaz.");
    }
}

public class VoteRequestValidator : AbstractValidator<VoteRequest>
{
    // Desteklenen emoji listesi — istemci keyfi emoji gönderemesin
    private static readonly HashSet<string> AllowedEmojis = ["👍", "👎", "❤️", "😂", "😮", "😢", "🔥", "🎉"];

    public VoteRequestValidator()
    {
        RuleFor(x => x.Emoji)
            .NotEmpty().WithMessage("Emoji boş olamaz.")
            .Must(e => AllowedEmojis.Contains(e))
            .WithMessage($"Geçersiz emoji. İzin verilenler: {string.Join(", ", AllowedEmojis)}");
    }
}
