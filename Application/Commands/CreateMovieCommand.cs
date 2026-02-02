using MediatR;
using movie_api.Domain.DTOs;

namespace movie_api.Application.Commands;

public record CreateMovieCommand(CreateMovieDto Movie) : IRequest<MovieDto>;
