using MediatR;
using movie_api.Domain.DTOs;

namespace movie_api.Application.Queries;

public record GetAllMoviesQuery : IRequest<IEnumerable<MovieDto>>;
