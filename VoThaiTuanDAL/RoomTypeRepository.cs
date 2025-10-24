using VoThaiTuanModels;

namespace VoThaiTuanDAL
{
    public class RoomTypeRepository : Repository<RoomType>, IRoomTypeRepository
    {
        public RoomTypeRepository(HotelDbContext context) : base(context)
        {
        }
    }
}
