using GenericRepo.Interface;
using GenericRepo.Models;

namespace GenericRepo.Services
{
    public class AdminService
    {
        private readonly IgenericRepo<Admin> _igeneric;
        public AdminService(IgenericRepo<Admin> igeneric)
        {
            _igeneric = igeneric;
        }

        public async Task<IEnumerable<Admin>> GetallAdmin()
        {
            var data = await _igeneric.GetAll();
            if (data == null)
            {
                return null;
            }
            return data;
        }


        public async Task<Admin> AddAdmin(Admin obj)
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


        public async Task<Admin> GetById(int id)
        {
            var userData = await _igeneric.GetById(id);
            if (userData != null)
            {
                return userData;
            }
            return null;
        }

        public async Task<bool> Update(Admin obj, int id)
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
