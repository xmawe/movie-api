using MediatR;
using movie_api.Domain.DTOs;
using movie_api.Domain.Entities;
using movie_api.Infrastructure.Data;

namespace movie_api.Application.Commands;

public class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, MovieDto>
{
    private readonly ApplicationDbContext _context;

    public CreateMovieCommandHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MovieDto> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
    {
        var movie = new Movie
        {
            Title = request.Movie.Title,
            Director = request.Movie.Director,
            Genre = request.Movie.Genre,
            ReleaseYear = request.Movie.ReleaseYear,
            Rating = request.Movie.Rating
        };

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync(cancellationToken);

        return new MovieDto(
            movie.Id,
            movie.Title,
            movie.Director,
            movie.Genre,
            movie.ReleaseYear,
            movie.Rating
        );
    }
}
