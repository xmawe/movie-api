using MediatR;
using movie_api.Domain.DTOs;

namespace movie_api.Application.Queries;

public record GetMovieByIdQuery(int Id) : IRequest<MovieDto?>;
