using FluentValidation;

namespace DeVault.Application.Features.Health.Queries.Ping
{
    public sealed class PingQueryValidator : AbstractValidator<PingQuery>
    {
        public PingQueryValidator()
        {
            RuleFor(x => x.Message)
                .MaximumLength(50)
                .WithMessage("Echo message must be 50 characters or fewer.");
        }
    }
}
