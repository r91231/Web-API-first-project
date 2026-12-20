using Repositories;
using Entities;

namespace Services
{
    public interface IRatingService
    {
        public int AddRating(Rating rating);
    }
}
