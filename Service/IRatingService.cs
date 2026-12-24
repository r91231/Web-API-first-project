using Repositories;
using Entities;

namespace Services
{
    public interface IRatingService
    {
        //The assignment asks all functions to use async/await: return Task<int> instead of int
        public int AddRating(Rating rating);
    }
}
