using Microsoft.AspNetCore.Mvc;
using Movie.Contracts.Contracts.Services;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Core.Paging;

namespace Movie.Presentation.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ReviewsController(IServiceManager serviceManager)
    {
        _serviceManager = serviceManager;
    }

    // GET: api/Movies/5/Reviews
    [HttpGet("/api/movies/{id}/reviews")]
    public async Task<ActionResult<PagedResult<ReviewDTO>>> GetReview(int id, int? pageSize, int? page)
    {

        if (!(await _serviceManager.VideoMovieService.VideoMovieExists(id))) return NotFound();
        List<Review> reviews = (await _serviceManager.ReviewService.GetAllAsync()).Where(e => e.MovieID == id).ToList();
        PaginatedList<ReviewDTO> Reviews = new PaginatedList<ReviewDTO>(reviews.
            Select(Review => new ReviewDTO
            {
                Id = Review.Id,
                Comment = Review.Comment,
                Rating = Review.Rating,
                ReviewerName = Review.ReviewerName
            }).ToList(),
                pageSize ?? 10, page ?? 1);
        return new PagedResult<ReviewDTO>(Reviews);
    }


    // POST: api/Movies/5/Reviews
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("/api/movies/{id}/reviews")]
    public async Task<ActionResult<ReviewDTO>> PostReview(ReviewCreateDTO reviewDTO, int id)
    {
        Review review = new Review(reviewDTO.ReviewerName, reviewDTO.Comment, reviewDTO.Rating);
        VideoMovie movie = await _serviceManager.VideoMovieService.GetAsync(id);
        if (movie == null)
        {
            return NotFound();
        }
        await _serviceManager.ReviewService.Add(review);
        movie.Reviews.Add(review);
        await _serviceManager.VideoMovieService.Update(movie);

        return CreatedAtAction("GetReview", new { id = review.Id }, reviewDTO);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _serviceManager.ReviewService.GetAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        await _serviceManager.ReviewService.Remove(review);

        return NoContent();
    }
}
