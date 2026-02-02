using MediatR;

namespace movie_api.Application.Commands;

public record DeleteMovieCommand(int Id) : IRequest<bool>;
