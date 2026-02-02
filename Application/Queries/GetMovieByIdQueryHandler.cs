using MediatR;
using Microsoft.EntityFrameworkCore;
using movie_api.Domain.DTOs;
using movie_api.Infrastructure.Data;

namespace movie_api.Application.Queries;

public class GetMovieByIdQueryHandler : IRequestHandler<GetMovieByIdQuery, MovieDto?>
{
    private readonly ApplicationDbContext _context;

    public GetMovieByIdQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<MovieDto?> Handle(GetMovieByIdQuery request, CancellationToken cancellationToken)
    {
        var movie = await _context.Movies
            .Where(m => m.Id == request.Id)
            .Select(m => new MovieDto(
                m.Id,
                m.Title,
                m.Director,
                m.Genre,
                m.ReleaseYear,
                m.Rating
            ))
            .FirstOrDefaultAsync(cancellationToken);

        return movie;
    }
}
