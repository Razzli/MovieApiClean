using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Entities;
using Movie.Data.Data;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly MovieApiCleanContext _context;
    private readonly IUnitOfWork _unitOfWork;
    public ReviewsController(MovieApiCleanContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _unitOfWork = unitOfWork;
    }

    // GET: api/Movies/5/Reviews
    [HttpGet("/api/movies/{id}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDTO>>> GetReview(int Id)
    {
        VideoMovie movie = await _context.Movie.FindAsync(Id);
        if (movie == null) {
            return NotFound();
        }
        List <ReviewDTO> Reviews = movie.Reviews.
            Select(Review => new ReviewDTO {
                Id = Review.Id, Comment = Review.Comment, Rating = Review.Rating, ReviewerName = Review.ReviewerName }).ToList();
        return Reviews;
    }


    // POST: api/Movies/5/Reviews
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost("/api/movies/{id}/reviews")]
    public async Task<ActionResult<ReviewDTO>> PostReview(ReviewCreateDTO reviewDTO)
    {
        Review review = new Review(reviewDTO.ReviewerName, reviewDTO.Comment, reviewDTO.Rating);
        _context.Review.Add(review);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetReview", new { id = review.Id }, reviewDTO);
    }

    // DELETE: api/Review/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int? id)
    {
        var review = await _context.Review.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        _context.Review.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool ReviewExists(int? id)
    {
        return _context.Review.Any(e => e.Id == id);
    }
}
