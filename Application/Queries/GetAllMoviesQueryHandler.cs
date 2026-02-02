using MediatR;
using Microsoft.EntityFrameworkCore;
using movie_api.Domain.DTOs;
using movie_api.Infrastructure.Data;

namespace movie_api.Application.Queries;

public class GetAllMoviesQueryHandler : IRequestHandler<GetAllMoviesQuery, IEnumerable<MovieDto>>
{
    private readonly ApplicationDbContext _context;

    public GetAllMoviesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MovieDto>> Handle(GetAllMoviesQuery request, CancellationToken cancellationToken)
    {
        var movies = await _context.Movies
            .Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.Director,
                m.Genre,
                m.ReleaseYear,
                m.Rating
            ))
            .ToListAsync(cancellationToken);

        return movies;
    }
}
