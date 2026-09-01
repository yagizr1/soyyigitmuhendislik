using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class AiChatHistoryManager : IAiChatHistoryService
    {
        private readonly IAiChatHistoryDal _aiChatHistoryDal;

        public AiChatHistoryManager(IAiChatHistoryDal aiChatHistoryDal)
        {
            _aiChatHistoryDal = aiChatHistoryDal;
        }

        public List<AiChatHistory> GetAll()
        {
            return _aiChatHistoryDal.GetList();
        }
    }
}
