using Movie.Contracts.Contracts.Services;
using Movie.Core.DomainContracts;
using Movie.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services.Services
{
    public class MovieDetailsService : IMovieDetailsService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MovieDetailsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task Add(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Add(movieDetails);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> AnyAsync()
        {
            return await _unitOfWork.MovieDetailsRepository.AnyAsync();
        }

        public async Task<IEnumerable<MovieDetails>> GetAllAsync()
        {
            return await _unitOfWork.MovieDetailsRepository.GetAllAsync();
        }

        public async Task<MovieDetails> GetAsync(int movieId)
        {
            return await _unitOfWork.MovieDetailsRepository.GetAsync(movieId);
        }

        public async Task<bool> MovieDetailsExist(int id)
        {
            return (await _unitOfWork.MovieDetailsRepository.GetAllAsync()).Any(e => e.Id == id);
        }

        public async Task Remove(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Remove(movieDetails);
            await _unitOfWork.CompleteAsync();
        }

        public async Task Update(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Update(movieDetails);
            await _unitOfWork.CompleteAsync();
        }
    }
}
