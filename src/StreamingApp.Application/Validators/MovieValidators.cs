using FluentValidation;
using StreamingApp.Application.DTOs;

namespace StreamingApp.Application.Validators
{
    public class CreateMovieDtoValidator : AbstractValidator<CreateMovieDto>
    {
        public CreateMovieDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
            RuleFor(x => x.VideoUrl).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ReleaseYear).GreaterThan(1888).When(x => x.ReleaseYear.HasValue);
            RuleFor(x => x.Rating).InclusiveBetween(0, 10).When(x => x.Rating.HasValue);
        }
    }

    public class UpdateMovieDtoValidator : AbstractValidator<UpdateMovieDto>
    {
        public UpdateMovieDtoValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Title).NotEmpty().MaximumLength(255);
            RuleFor(x => x.VideoUrl).NotEmpty().MaximumLength(500);
            RuleFor(x => x.ReleaseYear).GreaterThan(1888).When(x => x.ReleaseYear.HasValue);
            RuleFor(x => x.Rating).InclusiveBetween(0, 10).When(x => x.Rating.HasValue);
        }
    }
}
