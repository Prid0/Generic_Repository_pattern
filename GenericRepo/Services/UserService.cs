using GenericRepo.Interface;
using GenericRepo.Models;

namespace GenericRepo.Services
{
    public class UserService
    {
        private readonly IgenericRepo<users> _igeneric;
        public UserService(IgenericRepo<users> igeneric)
        {
            _igeneric = igeneric;
        }

        public async Task<IEnumerable<users>> GetallUser()
        {
            var data = await _igeneric.GetAll();
            if (data == null)
            {
                return null;
            }
            return await _igeneric.GetAll();
        }


        public async Task<users> Adduser(users obj)
        {
            if (obj != null)
            {
                await _igeneric.add(obj);
                await _igeneric.SaveChanges();
                return obj;
            }
            return null;

        }

        public async Task<bool> Delete(int id)
        {
            var ExistingData = await _igeneric.GetById(id);
            if (ExistingData != null)
            {
                await _igeneric.Delete(ExistingData);
                await _igeneric.SaveChanges();
                return true;
            }
            return false;
        }


        public async Task<users> GetById(int id)
        {
            var userData = await _igeneric.GetById(id);
            if (userData != null)
            {
                return userData;
            }
            return null;
        }

        public async Task<bool> Update(users obj, int id)
        {
            var ExistingData = await _igeneric.GetById(id);
            if (ExistingData != null)
            {
                await _igeneric.Update(obj);
                await _igeneric.SaveChanges();
                return true;
            }
            return false;
        }

    }

}
