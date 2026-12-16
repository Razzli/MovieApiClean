using Movie.Contracts.Contracts;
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
        public void Add(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Add(movieDetails);
            _unitOfWork.CompleteAsync();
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

        public void Remove(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Remove(movieDetails);
        }

        public void Update(MovieDetails movieDetails)
        {
            _unitOfWork.MovieDetailsRepository.Update(movieDetails);
        }
    }
}
