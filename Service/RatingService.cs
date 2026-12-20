using Repositories;
using Entities;

namespace Services
{
    public class RatingService:IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        public RatingService(IRatingRepository ratingRepository)
        {
            _ratingRepository = ratingRepository;
        }
        public int AddRating(Rating rating)
        {
            return _ratingRepository.AddRating(rating);
        }
    }
}
