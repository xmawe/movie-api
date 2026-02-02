using MediatR;
using movie_api.Domain.DTOs;

namespace movie_api.Application.Commands;

public record UpdateMovieCommand(int Id, UpdateMovieDto Movie) : IRequest<MovieDto?>;
