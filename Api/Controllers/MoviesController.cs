using MediatR;
using Microsoft.AspNetCore.Mvc;
using movie_api.Application.Commands;
using movie_api.Application.Queries;
using movie_api.Domain.DTOs;

namespace movie_api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MoviesController : ControllerBase
{
    private readonly IMediator _mediator;

    public MoviesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Gets all movies
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<MovieDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetAll()
    {
        var movies = await _mediator.Send(new GetAllMoviesQuery());
        return Ok(movies);
    }

    /// <summary>
    /// Gets a specific movie by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MovieDto>> GetById(int id)
    {
        var movie = await _mediator.Send(new GetMovieByIdQuery(id));
        
        if (movie == null)
            return NotFound();

        return Ok(movie);
    }

    /// <summary>
    /// Creates a new movie
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieDto>> Create([FromBody] CreateMovieDto createMovieDto)
    {
        var movie = await _mediator.Send(new CreateMovieCommand(createMovieDto));
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    /// <summary>
    /// Updates an existing movie
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(MovieDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<MovieDto>> Update(int id, [FromBody] UpdateMovieDto updateMovieDto)
    {
        var movie = await _mediator.Send(new UpdateMovieCommand(id, updateMovieDto));
        
        if (movie == null)
            return NotFound();

        return Ok(movie);
    }

    /// <summary>
    /// Deletes a movie
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _mediator.Send(new DeleteMovieCommand(id));
        
        if (!result)
            return NotFound();

        return NoContent();
    }
}
